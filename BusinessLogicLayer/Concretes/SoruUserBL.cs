using AutoMapper;
using BusinessLogicLayer.Abstracts;
using Core.Enums;
using Core.Paging;
using Core.ResultType;
using DataAccessLayer.EntityFramework.Abstracts;
using DataAccessLayer.EntityFramework.Concretes;
using DataTransferObject.CozumlemeSoruUser;
using DataTransferObject.Home;
using DataTransferObject.Soru;
using DataTransferObject.SoruUser;
using DataTransferObject.SoruUser.Excel;
using Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Concretes
{
    public class SoruUserBL : ISoruUserBL
    {
        private readonly ISoruUserRepository _soruUserRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICozumlemeSoruUserRepository _cozumlemeSoruUserRepository;
        private readonly ISoruRepository _soruRepository;
        private readonly IMapper _mapper;

        public SoruUserBL(ISoruUserRepository soruUserRepository, IMapper mapper, ISoruRepository soruRepository, ICozumlemeSoruUserRepository cozumlemeSoruUserRepository, IUserRepository userRepository)
        {
            _soruUserRepository = soruUserRepository;
            _mapper = mapper;
            _soruRepository = soruRepository;
            _cozumlemeSoruUserRepository = cozumlemeSoruUserRepository;
            _userRepository = userRepository;
        }

        public Result<List<SoruUserDTO>> Add(SoruUserBulkDTO model)
        {
            if (model.UserId <= 0)
                return new Result<List<SoruUserDTO>>(false, "Kullanıcı bilgisi zorunludur.");

            if (model.Cevaplar == null || !model.Cevaplar.Any())
                return new Result<List<SoruUserDTO>>(false, "Cevap listesi boş olamaz.");

            var partBreakQuestionCount = (int)SimulationPartBreak.FirstPartQuestionCount;

            // Senaryo içeriklerini gerçek oynatılma sırasına göre al.
            var siraliSorular = _soruRepository
                .GetAsList(x => true)
                .OrderBy(x => x.Order ?? int.MaxValue)
                .ThenBy(x => x.Id)
                .ToList();

            // İlk bölümdeki senaryo adımlarını belirle.
            var ilkPartSorulari = siraliSorular
                .Take(partBreakQuestionCount)
                .ToList();

            // İlk bölümde cevap gerektiren soruların ID'lerini al.
            var ilkPartCevaplanacakSoruIds = ilkPartSorulari
                .Where(x => !string.IsNullOrWhiteSpace(x.SoruMetni))
                .Select(x => x.Id)
                .ToHashSet();

            var totalQuestionCount = siraliSorular.Count(x => !string.IsNullOrWhiteSpace(x.SoruMetni));
            var soruPuani = CalculateQuestionScore(totalQuestionCount);
            var existingAnsweredQuestionIds = _soruUserRepository
                .GetAsList(x => x.UserId == model.UserId)
                .Select(x => x.SoruId)
                .Distinct()
                .ToList();

            var incomingQuestionIds = model.Cevaplar
                .Select(x => x.SoruId)
                .Distinct()
                .ToList();

            // Daha önce kaydedilmiş ve şimdi gönderilen cevapların ID'leri.
            var toplamCevaplananIds = existingAnsweredQuestionIds
                .Union(incomingQuestionIds)
                .ToHashSet();


            // Tüm senaryoda cevap gerektiren soruların ID'leri.
            var tumCevaplanacakSoruIds = siraliSorular
                .Where(x => !string.IsNullOrWhiteSpace(x.SoruMetni))
                .Select(x => x.Id)
                .ToHashSet();

            // Tüm cevap gerektiren sorular tamamlandı mı?
            var tumCevaplarTamam =
                tumCevaplanacakSoruIds.All(id =>
                    toplamCevaplananIds.Contains(id));

            var isFirstPartSubmit = existingAnsweredQuestionIds.Count == 0;
            var isBreakSubmit =
    !tumCevaplarTamam && toplamCevaplananIds.SetEquals(ilkPartCevaplanacakSoruIds);

            var savedList = new List<SoruUserDTO>();

            foreach (var cevap in model.Cevaplar)
            {
                if (cevap.SoruId <= 0)
                    return new Result<List<SoruUserDTO>>(false, "Soru bilgisi eksik.");

                if (string.IsNullOrWhiteSpace(cevap.VerilenCevap))
                    return new Result<List<SoruUserDTO>>(false, "Cevap boş olamaz.");

                var soru = _soruRepository.Get(x => x.Id == cevap.SoruId);

                if (soru == null)
                    return new Result<List<SoruUserDTO>>(false, $"Soru bulunamadı. SoruId: {cevap.SoruId}");
                if (string.IsNullOrWhiteSpace(soru.SoruMetni))
                {
                    return new Result<List<SoruUserDTO>>(
                        false,
                        "Sadece video içeren kayıtlar puanlanamaz."
                    );
                }
                var verilenCevap = cevap.VerilenCevap.Trim();

                var dogruCevap = soru.DogruCevap != null &&
                                 soru.DogruCevap.TryGetValue("key", out var key)
                    ? key?.Trim() ?? ""
                    : "";

                // Açık uçlu soru: soru metni var, ancak cevap şıkları yok.
                var acikUcluMu =
                    !string.IsNullOrWhiteSpace(soru.SoruMetni) &&
                    (soru.Cevaplar == null || !soru.Cevaplar.Any());

                // Açık uçlu sorularda boş cevap kontrolü yukarıda yapıldığı için
                // gönderilen her geçerli cevap 10 puan alır.
                decimal puan = acikUcluMu
    ? soruPuani
    : string.Equals(
        verilenCevap,
        dogruCevap,
        StringComparison.OrdinalIgnoreCase)
        ? soruPuani
        : 0m;
                _soruUserRepository.ClearTracking();
                var eskiCevap = _soruUserRepository.Get(x =>
                    x.SoruId == cevap.SoruId &&
                    x.UserId == model.UserId
                );

                if (eskiCevap != null)
                {
                    eskiCevap.VerilenCevap = verilenCevap;
                    eskiCevap.Puan = puan;
                    eskiCevap.UpdatedAt = DateTime.Now;

                    eskiCevap.CevaplamaSuresiSaniye = cevap.CevaplamaSuresiSaniye;
                    eskiCevap.AciklamaOkumaSuresiSaniye = cevap.AciklamaOkumaSuresiSaniye;
                    _soruUserRepository.Update(eskiCevap);

                    savedList.Add(_mapper.Map<SoruUserDTO>(eskiCevap));
                }
                else
                {
                    var entity = new SoruUser
                    {
                        SoruId = cevap.SoruId,
                        UserId = model.UserId,
                        VerilenCevap = verilenCevap,
                        Puan = puan,
                        CreatedAt = DateTime.Now,

                        CevaplamaSuresiSaniye = cevap.CevaplamaSuresiSaniye,
                        AciklamaOkumaSuresiSaniye = cevap.AciklamaOkumaSuresiSaniye,
                    };

                    _soruUserRepository.Add(entity);

                    savedList.Add(_mapper.Map<SoruUserDTO>(entity));
                }
            }
            var guncelSoruIds = siraliSorular
    .Where(x => !string.IsNullOrWhiteSpace(x.SoruMetni))
    .Select(x => x.Id)
    .ToHashSet();

            var kullaniciCevaplari = _soruUserRepository
                .GetAsList(x => x.UserId == model.UserId && x.IsActive)
                .Where(x => guncelSoruIds.Contains(x.SoruId))
                .GroupBy(x => x.SoruId)
                .Select(x => x.OrderByDescending(y => y.Id).First())
                .ToList();

            var dogruCevapSayisi = kullaniciCevaplari
     .Count(x => x.Puan > 0);

            var toplamPuan = CalculateScore(
                dogruCevapSayisi,
                totalQuestionCount
            );

            var user = _userRepository.Get(
                x => x.Id == model.UserId && x.IsActive
            );

            if (user != null)
            {
                user.ToplamPuan = toplamPuan;
                user.UpdatedAt = DateTime.Now;

                _userRepository.Update(user);
            }

            return new Result<List<SoruUserDTO>>(
                true,
                savedList,
                "Cevaplar başarıyla kaydedildi."
            );
        } 
        public Result<IPaginate<UserAnswerReportDTO>> GetUserAnswerReports(UserAnswerReportRequestDTO request)
        {
            var totalQuestionCount = GetTotalQuestionCount();
            var answers = GetScoringAnswers();

            var cozumlemeAnswers = _cozumlemeSoruUserRepository.GetAsList(
                x => true,
                include: x => x.Include(y => y.User)
            );

            var reports = answers
                .GroupBy(x => new
                {
                    x.UserId,
                    UserName = x.User != null ? x.User.UserName : "-",
                    Phone = x.User != null ? x.User.Phone : "-",
                    OgrenciNo = x.User != null ? x.User.OgrenciNo : "-"
                })
                .Select(group => new UserAnswerReportDTO
                {
                    UserId = group.Key.UserId,
                    UserName = group.Key.UserName,

                    Phone = group.Key.Phone,
                    OgrenciNo = group.Key.OgrenciNo,
                    TotalQuestion = group.Count(),
                    CorrectCount = group.Count(x => x.Puan > 0),
                    WrongCount = group.Count(x => x.Puan == 0),
                    TotalScore = CalculateScore(
    group.Count(x => x.Puan > 0),
    totalQuestionCount
),

                    SuccessRate = group.Count() == 0
                        ? 0
                        : Math.Round((double)group.Count(x => x.Puan > 0) / group.Count() * 100, 2),

                    Answers = group.Select(x => new UserAnswerDetailDTO
                    {
                        SoruId = x.SoruId,
                        SoruMetni = x.Soru != null ? x.Soru.SoruMetni : "-",
                        VerilenCevap = x.VerilenCevap,
                        DogruCevap = x.Soru != null &&
                                     x.Soru.DogruCevap != null &&
                                     x.Soru.DogruCevap.ContainsKey("key")
                            ? x.Soru.DogruCevap["key"]
                            : "-",
                        Puan = x.Puan > 0 ? CalculateQuestionScore(totalQuestionCount) : 0m,
                        CevaplamaSuresiSaniye = x.CevaplamaSuresiSaniye,
                        AciklamaOkumaSuresiSaniye = x.AciklamaOkumaSuresiSaniye
                    }).ToList(),

                    CozumlemeSorular = cozumlemeAnswers
                        .Where(c => c.UserId == group.Key.UserId)
                        .Select(c => _mapper.Map<CozumlemeSoruUserDTO>(c))
                        .ToList()
                })
                .OrderByDescending(x => x.TotalScore)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.ToLower();

                reports = reports.Where(x =>
                    x.UserName != null &&
                    x.UserName.ToLower().Contains(search)
                );
            }

            var reportList = reports.ToList();

            var summaryTotalUsers = reportList.Count;
            var summaryTotalAnswers = reportList.Sum(x => x.TotalQuestion);
            var summaryTotalScore = reportList.Sum(x => x.TotalScore);
            var summaryAverageScore = summaryTotalUsers == 0 ? 0 : Math.Round( (double)summaryTotalScore / summaryTotalUsers, 2 );
            var summaryAverageSuccess = reportList.Count == 0
                ? 0
                : Math.Round(reportList.Average(x => x.SuccessRate), 2);

            foreach (var item in reportList)
            {
                item.SummaryTotalUsers = summaryTotalUsers;
                item.SummaryTotalAnswers = summaryTotalAnswers;
                item.SummaryAverageScore = summaryAverageScore;
                item.SummaryAverageSuccess = summaryAverageSuccess;
            }

            var pagedReports = reportList
                .AsQueryable()
                .ToPaginate(
                    index: request.Page,
                    size: request.Size,
                    from: 0
                );

            return new Result<IPaginate<UserAnswerReportDTO>>(
                true,
                pagedReports,
                "Kullanıcı cevap raporları listelendi."
            );
        }
        public Result<UserAnswerExcelExportDTO> GetUserAnswerExcelExportData()
        {
            var totalQuestionCount = GetTotalQuestionCount();
            var answers = GetScoringAnswers();

            var totalUsers = answers.Select(x => x.UserId).Distinct().Count();
            var totalAnswers = answers.Count;
            var correctCount = answers.Count(x => x.Puan > 0);
            var wrongCount = answers.Count(x => x.Puan == 0);
            var totalScore = answers
    .GroupBy(x => x.UserId)
    .Sum(g => CalculateScore(
        g.Count(x => x.Puan > 0),
        totalQuestionCount
    ));

             
            var averageScore = totalUsers == 0
    ? 0
    : Math.Round((double)totalScore / totalUsers, 2);
            var successRate = totalAnswers == 0
                ? 0
                : Math.Round((double)correctCount / totalAnswers * 100, 2);

            var avgAnswerTime = totalAnswers == 0
                ? 0
                : Math.Round(answers.Average(x => x.CevaplamaSuresiSaniye ?? 0), 2);

            var avgExplanationTime = totalAnswers == 0
                ? 0
                : Math.Round(answers.Average(x => x.AciklamaOkumaSuresiSaniye ?? 0), 2);

            var summary = new List<UserAnswerExcelSummaryModel>
    {
        new() { Baslik = "Toplam Kullanıcı", Deger = totalUsers.ToString() },
        new() { Baslik = "Toplam Cevap", Deger = totalAnswers.ToString() },
        new() { Baslik = "Doğru Cevap", Deger = correctCount.ToString() },
        new() { Baslik = "Yanlış Cevap", Deger = wrongCount.ToString() },
        new() { Baslik = "Toplam Puan", Deger = totalScore.ToString( "F2", new System.Globalization.CultureInfo("tr-TR")) },
        new() { Baslik = "Ortalama Puan", Deger = averageScore.ToString( "F2", new System.Globalization.CultureInfo("tr-TR")) },
        new() { Baslik = "Başarı Oranı (%)", Deger = successRate.ToString() },
        new() { Baslik = "Ortalama Cevaplama Süresi (sn)", Deger = avgAnswerTime.ToString() },
        new() { Baslik = "Ortalama Açıklama Okuma Süresi (sn)", Deger = avgExplanationTime.ToString() },
        new() { Baslik = "Rapor Tarihi", Deger = DateTime.Now.ToString("dd.MM.yyyy HH:mm") }
    };

            var userReports = answers
                .GroupBy(x => new
                {
                    x.UserId,
                    UserName = x.User != null ? x.User.UserName : "-",
                    Username = x.User != null ? x.User.UserName : "-",
                    OgrenciNo = x.User != null ? x.User.OgrenciNo : "-",
                    Phone = x.User != null ? x.User.Phone : "-"
                })
                .Select(g =>
                {
                    var total = g.Count();
                    var correct = g.Count(x => x.Puan > 0);
                    var wrong = g.Count(x => x.Puan == 0);
                    var score = CalculateScore(correct, totalQuestionCount);

                    return new UserAnswerExcelUserReportModel
                    {
                        KullaniciId = g.Key.UserId,
                        AdSoyad = g.Key.UserName,
                        KullaniciAdi = g.Key.Username,
                        OgrenciNo = g.Key.OgrenciNo,
                        Telefon = g.Key.Phone,

                        ToplamCevap = total,
                        DogruSayisi = correct,
                        YanlisSayisi = wrong,

                        ToplamPuan = score,
                        OrtalamaPuan = total == 0 ? 0 : Math.Round((double)score / total, 2),
                        BasariOrani = total == 0 ? 0 : Math.Round((double)correct / total * 100, 2),

                        OrtalamaCevaplamaSuresiSn = Math.Round(g.Average(x => x.CevaplamaSuresiSaniye ?? 0), 2),
                        OrtalamaAciklamaOkumaSuresiSn = Math.Round(g.Average(x => x.AciklamaOkumaSuresiSaniye ?? 0), 2)
                    };
                })
                .OrderByDescending(x => x.OrtalamaPuan)
                .ThenByDescending(x => x.BasariOrani)
                .ToList();

            var details = answers
                .OrderBy(x => x.UserId)
                .ThenBy(x => x.SoruId)
                .Select(x =>
                {
                    var dogruCevap = x.Soru != null &&
                                     x.Soru.DogruCevap != null &&
                                     x.Soru.DogruCevap.ContainsKey("key")
                        ? x.Soru.DogruCevap["key"]
                        : "-";

                    return new UserAnswerExcelDetailModel
                    {
                        KullaniciId = x.UserId,
                        AdSoyad = x.User?.UserName ?? "-",
                        KullaniciAdi = x.User?.UserName ?? "-",
                        OgrenciNo = x.User?.OgrenciNo ?? "-",
                        Telefon = x.User?.Phone ?? "-",
                        SoruMetni = x.Soru?.SoruMetni ?? "-",
                        VerilenCevap = x.VerilenCevap ?? "-",
                        DogruCevap = dogruCevap,
                        Durum = x.Puan > 0 ? "Doğru" : "Yanlış",
                        Puan = x.Puan > 0 ? CalculateQuestionScore(totalQuestionCount)  : 0m,
                        CevaplamaSuresiSn = x.CevaplamaSuresiSaniye ?? 0,
                        AciklamaOkumaSuresiSn = x.AciklamaOkumaSuresiSaniye ?? 0,

                        CevapTarihi = x.CreatedAt
                    };
                })
                .ToList();

            var exportDto = new UserAnswerExcelExportDTO
            {
                Summary = summary,
                UserReports = userReports,
                Details = details
            };

            return new Result<UserAnswerExcelExportDTO>(
                true,
                exportDto,
                "Excel rapor verisi hazırlandı."
            );
        }
        public Result<bool> Delete(int id)
        {
            var entity = _soruUserRepository.Get(x => x.Id == id);

            if (entity == null)
                return new Result<bool>(false, "Silinecek kayıt bulunamadı");

            _soruUserRepository.Delete(entity);
            return new Result<bool>(true, true, "Kayıt başarıyla silindi");
        }

        public Result<List<SoruUserDTO>> GetAll()
        {
            Result<List<SoruUserDTO>> result;
            var Sorus = _soruUserRepository.GetAsList(orderBy: x => x.OrderByDescending(y => y.Id));
            if (Sorus != null && Sorus.Count > 0)
            {
                List<SoruUserDTO> returnedSorus = _mapper.Map<List<SoruUserDTO>>(Sorus);
                result = new Result<List<SoruUserDTO>>(true, returnedSorus, "Semptom Listesi Başarıyla Getirildi");
                return result;
            }
            result = new Result<List<SoruUserDTO>>(false, "Semptom Listesi Boş");
            return result;
        }

        public Result<SoruUserDTO> GetById(int id)
        {
            var entity = _soruUserRepository.Get(x => x.Id == id);

            if (entity == null)
                return new Result<SoruUserDTO>(false, "Güncellenecek kayıt bulunamadı");


            var resultDto = _mapper.Map<SoruUserDTO>(entity);

            return new Result<SoruUserDTO>(true, resultDto, "Kayıt başarıyla güncellendi");
        }

        public Result<SoruUserDTO> Update(SoruUserDTO model)
        {
            var entity = _soruUserRepository.Get(x => x.Id == model.Id);

            if (entity == null)
                return new Result<SoruUserDTO>(false, "Güncellenecek kayıt bulunamadı");

            _soruUserRepository.Update(entity);

            var resultDto = _mapper.Map<SoruUserDTO>(entity);

            return new Result<SoruUserDTO>(true, resultDto, "Kayıt başarıyla güncellendi");
        }
        public Result<DashboardDTO> GetDashboardData()
        {
            var totalQuestionCount = GetTotalQuestionCount();
            var users = _userRepository.GetAsList(x => true && x.RoleId == 2 && x.IsActive == true).ToList();

            var answers = GetScoringAnswers();

            var cozumlemeAnswers = _cozumlemeSoruUserRepository.GetAsList(
                x => true,
                include: x => x.Include(y => y.User)
            ).ToList();

            var totalStudents = users.Count;

            var simulationCompleted = users.Count(x => x.SimulasyonTamamlandiMi);
            var analysisCompleted = users.Count(x => x.CozumlemeTamamlandiMi);

            var totalAnswers = answers.Count;
            var correctAnswers = answers.Count(x => x.Puan > 0);
            var wrongAnswers = answers.Count(x => x.Puan == 0);

            var totalScore = answers
    .GroupBy(x => x.UserId)
    .Sum(g => CalculateScore(
        g.Count(x => x.Puan > 0),
        totalQuestionCount
    ));

            var dashboard = new DashboardDTO
            {
                TotalStudentCount = totalStudents,
                SimulationCompletedCount = simulationCompleted,
                AnalysisCompletedCount = analysisCompleted,

                TotalAnswerCount = totalAnswers,
                CorrectAnswerCount = correctAnswers,
                WrongAnswerCount = wrongAnswers,

                TotalScore = totalScore,

                AverageScore = totalStudents == 0
                    ? 0
                    : Math.Round((double)totalScore / totalStudents, 2),

                SimulationCompletedRate = totalStudents == 0
                    ? 0
                    : Math.Round((double)simulationCompleted / totalStudents * 100, 2),

                AnalysisCompletedRate = totalStudents == 0
                    ? 0
                    : Math.Round((double)analysisCompleted / totalStudents * 100, 2),

                SuccessRate = totalAnswers == 0
                    ? 0
                    : Math.Round((double)correctAnswers / totalAnswers * 100, 2)
            };

            var allUserScores = answers
                .GroupBy(x => new
                {
                    x.UserId,
                    UserName = x.User != null ? x.User.UserName : "-",
                    OgrenciNo = x.User != null ? x.User.OgrenciNo : "-",
                    Name = x.User != null ? x.User.Name : "-",
                    Surname = x.User != null ? x.User.Surname : "-",
                })
                .Select(group => new DashboardTopUserDTO
                {
                    UserId = group.Key.UserId,
                    UserName = group.Key.UserName,
                    Name = group.Key.Name,
                    Surname = group.Key.Surname,
                    OgrenciNo = group.Key.OgrenciNo,
                    TotalScore = CalculateScore( group.Count(x => x.Puan > 0), totalQuestionCount ),
                    CorrectCount = group.Count(x => x.Puan > 0),
                    WrongCount = group.Count(x => x.Puan == 0),
                    SuccessRate = group.Count() == 0
                        ? 0
                        : Math.Round((double)group.Count(x => x.Puan > 0) / group.Count() * 100, 2)
                })
                .OrderByDescending(x => x.TotalScore)
.ToList();

            dashboard.TopUsers = allUserScores
                .Take(10)
                .ToList();

            dashboard.ScoreDistribution = new List<DashboardScoreDistributionDTO>
            {
                new DashboardScoreDistributionDTO
                {
                    Label = "90 - 100 Puan",
                    Count = allUserScores.Count(
                        x => x.TotalScore >= 90)
                },
                new DashboardScoreDistributionDTO
                {
                    Label = "70 - 89,99 Puan",
                    Count = allUserScores.Count(
                        x => x.TotalScore >= 70 &&
                             x.TotalScore < 90)
                },
                new DashboardScoreDistributionDTO
                {
                    Label = "50 - 69,99 Puan",
                    Count = allUserScores.Count(
                        x => x.TotalScore >= 50 &&
                             x.TotalScore < 70)
                },
                new DashboardScoreDistributionDTO
                {
                    Label = "0 - 49,99 Puan",
                    Count = allUserScores.Count(
                        x => x.TotalScore < 50)
                }
            };

            var answerActivities = answers
                .OrderByDescending(x => x.CreatedAt)
                .Take(10)
                .Select(x => new DashboardRecentActivityDTO
                {
                    UserId = x.UserId,
                    UserName = x.User != null ? x.User.UserName : "-",
                    Name = x.User != null ? x.User.Name : "-",
                    Surname = x.User != null ? x.User.Surname : "-",
                    ActivityType = "Soru Cevabı",
                    Description = $"Soruya {x.VerilenCevap} cevabı verildi. Puan: " + (x.Puan > 0 ? CalculateQuestionScore(totalQuestionCount) : 0m) .ToString("F2", new System.Globalization.CultureInfo("tr-TR")),
                    Date = x.CreatedAt
                });

            var analysisActivities = cozumlemeAnswers
                .OrderByDescending(x => x.CreatedAt)
                .Take(10)
                .Select(x => new DashboardRecentActivityDTO
                {
                    UserId = x.UserId,
                    UserName = x.User != null ? x.User.UserName : "-",
                    Name = x.User != null ? x.User.Name : "-",
                    Surname = x.User != null ? x.User.Surname : "-",
                    ActivityType = "Çözümleme",
                    Description = $"{x.Asama} çözümleme cevabı gönderildi.",
                    Date = x.CreatedAt
                });

            dashboard.RecentActivities = answerActivities
                .Concat(analysisActivities)
                .OrderByDescending(x => x.Date)
                .Take(10)
                .ToList();

            return new Result<DashboardDTO>(
                true,
                dashboard,
                "Dashboard verileri listelendi."
            );
        }
        public Result<bool> CompleteSimulation(int userId)
        {
            if (userId <= 0)
                return new Result<bool>(false, "Kullanıcı bilgisi zorunludur.");

            var user = _userRepository.Get(x => x.Id == userId);

            if (user == null)
                return new Result<bool>(false, "Kullanıcı bulunamadı.");

            if (user.SimulasyonTamamlandiMi)
                return new Result<bool>(
                    true,
                    true,
                    "Simülasyon zaten tamamlanmış."
                );

            user.SimulasyonTamamlandiMi = true;
            user.UpdatedAt = DateTime.Now;

            _userRepository.Update(user);

            return new Result<bool>(
                true,
                true,
                "Simülasyon başarıyla tamamlandı."
            );
        }
        public Result<MobileCompetitionHomeDTO> GetMobileCompetitionHome(int userId)
        {
            var totalQuestionCount = GetTotalQuestionCount();
            var user = _userRepository.Get(x => x.Id == userId);

            if (user == null)
                return new Result<MobileCompetitionHomeDTO>(false, "Kullanıcı bulunamadı.");

            if (!user.SimulasyonTamamlandiMi)
            {
                return new Result<MobileCompetitionHomeDTO>(
                    false,
                    "Lütfen önce soruları cevaplayınız."
                );
            }

            var users = _userRepository
    .GetAsList(x => x.SimulasyonTamamlandiMi && x.IsActive)
    .ToList();

            var answers = GetScoringAnswers();

            var rankedUsers = users
                .Select(u =>
                {
                    var userAnswers = answers.Where(a => a.UserId == u.Id).ToList();

                    return new
                    {
                        UserId = u.Id,
                        UserName = u.UserName,
                        TotalScore = CalculateScore(
    userAnswers.Count(a => a.Puan > 0),
    totalQuestionCount
),
                        TotalAnswerCount = userAnswers.Count,
                        CorrectCount = userAnswers.Count(a => a.Puan > 0),
                        WrongCount = userAnswers.Count(a => a.Puan == 0)
                    };
                })
                .OrderByDescending(x => x.TotalScore)
                .ThenBy(x => x.UserName)
                .ToList();

            var rankedWithIndex = rankedUsers
                .Select((x, index) => new MobileLeaderboardUserDTO
                {
                    UserId = x.UserId,
                    UserName = x.UserName,
                    TotalScore = x.TotalScore,
                    Sira = index + 1,
                    IsCurrentUser = x.UserId == userId
                })
                .ToList();

            var currentRank = rankedWithIndex.FirstOrDefault(x => x.UserId == userId);

            if (currentRank == null)
            {
                return new Result<MobileCompetitionHomeDTO>(
                    false,
                    "Kullanıcının sıralama bilgisi bulunamadı."
                );
            }

            var currentStats = rankedUsers.First(x => x.UserId == userId);

            var currentIndex = currentRank.Sira - 1;

            var nearbyUsers = rankedWithIndex
                .Skip(Math.Max(currentIndex - 2, 0))
                .Take(5)
                .ToList();

            var response = new MobileCompetitionHomeDTO
            {
                UserId = user.Id,
                UserName = user.UserName,

                TotalScore = currentStats.TotalScore,
                Rank = currentRank.Sira,
                TotalParticipantCount = rankedWithIndex.Count(),

                TotalAnswerCount = currentStats.TotalAnswerCount,
                CorrectCount = currentStats.CorrectCount,
                WrongCount = currentStats.WrongCount,

                SuccessRate = currentStats.TotalAnswerCount == 0
                    ? 0
                    : Math.Round((double)currentStats.CorrectCount / currentStats.TotalAnswerCount * 100, 2),

                StatusMessage = "Tebrikler, sonuçlarınız hazır.",

                Leaderboard = rankedWithIndex
                    .Take(10)
                    .ToList(),

                NearbyUsers = nearbyUsers
            };

            return new Result<MobileCompetitionHomeDTO>(
                true,
                response,
                "Kullanıcı yarışma ana sayfası getirildi."
            );
        }
        private List<SoruUser> GetScoringAnswers()
        {
            var soruIds = _soruRepository
                .GetAsList(x => true)
                .Where(x => !string.IsNullOrWhiteSpace(x.SoruMetni))
                .Select(x => x.Id)
                .ToHashSet();

            return _soruUserRepository
                .GetAsList(
                    x => x.IsActive,
                    include: x => x
                        .Include(y => y.User)
                        .Include(y => y.Soru)
                )
                .Where(x => soruIds.Contains(x.SoruId))
                .Where(x => x.User != null && x.User.IsActive)
                .GroupBy(x => new
                {
                    x.UserId,
                    x.SoruId
                })
                .Select(g => g.OrderByDescending(x => x.Id).First())
                .ToList();
        }
        private decimal CalculateScore( int correctCount, int totalQuestionCount)
        {
            if (totalQuestionCount <= 0)
                return 0m;

            return Math.Round(
                (100m * correctCount) / totalQuestionCount,
                2,
                MidpointRounding.AwayFromZero
            );
        }
        private decimal CalculateQuestionScore(int totalQuestionCount)
        {
            if (totalQuestionCount <= 0)
                return 0m;

            return Math.Round(
                100m / totalQuestionCount,
                2,
                MidpointRounding.AwayFromZero
            );
        }
        private int GetTotalQuestionCount()
        {
            return _soruRepository.GetAsList(x => true)
                .Count(x => !string.IsNullOrWhiteSpace(x.SoruMetni));
        }
    }
}
