using AracBakim.Business.Interfaces;
using AracBakim.Entities.DTOs;
using AracBakim.Entities.Entity;
using AracBakim.Entities.Wrapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LineController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IServiceManager _serviceManager;
        private readonly ILogger<LineController> _logger;

        public LineController(IServiceManager serviceManager, ILogger<LineController> logger, ApplicationDbContext db)
        {
            _db=db;
            _serviceManager = serviceManager;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLines([FromQuery] bool trackChanges = false)
        {
            try
            {
                _logger.LogInformation("Tüm hatlar listeleniyor");
                
                var lines = _serviceManager.lineService.FindAll(trackChanges);
                var result = lines.ToList();

                _logger.LogInformation($"{result.Count} hat bulundu");

                return Ok(new ApiResponse<List<LineDto>>
                {
                    Success = true,
                    Message = "Hatlar başarıyla listelendi",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hatlar listelenirken hata oluştu");
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Hatlar listelenirken bir hata oluştu",
                    Data = null
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLineById(int id, [FromQuery] bool trackChanges = false)
        {
            try
            {
                _logger.LogInformation($"ID: {id} olan hat aranıyor");

                var line = _serviceManager.lineService.FindById(id, trackChanges);

                if (line == null)
                {
                    _logger.LogWarning($"ID: {id} olan hat bulunamadı");
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = $"ID: {id} olan hat bulunamadı",
                        Data = null
                    });
                }

                _logger.LogInformation($"ID: {id} olan hat bulundu");

                return Ok(new ApiResponse<LineDto>
                {
                    Success = true,
                    Message = "Hat başarıyla bulundu",
                    Data = line
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ID: {id} olan hat alınırken hata oluştu");
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Hat alınırken bir hata oluştu",
                    Data = null
                });
            }
        }



        [HttpPost]
        public async Task<IActionResult> CreateLine([FromBody] LineCreateDto lineCreateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Geçersiz model durumu");
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Geçersiz veri",
                        Data = ModelState
                    });
                }

                _logger.LogInformation($"Yeni hat oluşturuluyor: {lineCreateDto.LineId}");

                // Aynı LineId'ye sahip hat var mı kontrol et
                if (_serviceManager.lineService.ExistsByLineId(lineCreateDto.LineId))
                {
                    _logger.LogWarning($"Bu hat ID'si zaten mevcut: {lineCreateDto.LineId}");
                    return Conflict(new ApiResponse<object>
                    {
                        Success = false,
                        Message = $"Bu hat ID'si zaten mevcut: {lineCreateDto.LineId}",
                        Data = null
                    });
                }

                var createdLine = _serviceManager.lineService.Create(lineCreateDto);

                _logger.LogInformation($"Hat başarıyla oluşturuldu. ID: {createdLine.Id}");

                return CreatedAtAction(nameof(GetLineById), new { id = createdLine.Id }, new ApiResponse<LineDto>
                {
                    Success = true,
                    Message = "Hat başarıyla oluşturuldu",
                    Data = createdLine
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Hat oluşturulurken işlem hatası");
                return Conflict(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null
                });
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
            {
                _logger.LogError(ex, "Veritabanı güncelleme hatası");
                
                if (ex.InnerException?.Message.Contains("duplicate key") == true || 
                    ex.InnerException?.Message.Contains("unique constraint") == true)
                {
                    return Conflict(new ApiResponse<object>
                    {
                        Success = false,
                        Message = $"Bu hat ID'si zaten mevcut: {lineCreateDto.LineId}",
                        Data = null
                    });
                }
                
                return Conflict(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Veritabanı hatası: {ex.InnerException?.Message ?? ex.Message}",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hat oluşturulurken hata oluştu");
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Hata detayı: {ex.Message}",
                    Data = null
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLine(int id, [FromBody] UpdateLineRequest req)
        {
            //try
            //{
            //    if (!ModelState.IsValid)
            //    {
            //        _logger.LogWarning("Geçersiz model durumu");
            //        return BadRequest(new ApiResponse<object>
            //        {
            //            Success = false,
            //            Message = "Geçersiz veri",
            //            Data = ModelState
            //        });
            //    }

            //    if (id != lineUpdateDto.Id)
            //    {
            //        _logger.LogWarning($"URL ID ({id}) ile body ID ({lineUpdateDto.Id}) eşleşmiyor");
            //        return BadRequest(new ApiResponse<object>
            //        {
            //            Success = false,
            //            Message = "URL ID ile body ID eşleşmiyor",
            //            Data = null
            //        });
            //    }

            //    _logger.LogInformation($"Hat güncelleniyor. ID: {id}");

            //    // Hat var mı kontrol et
            //    if (!_serviceManager.lineService.Exists(id))
            //    {
            //        _logger.LogWarning($"ID: {id} olan hat bulunamadı");
            //        return NotFound(new ApiResponse<object>
            //        {
            //            Success = false,
            //            Message = $"ID: {id} olan hat bulunamadı",
            //            Data = null
            //        });
            //    }

            //    _serviceManager.lineService.Update(lineUpdateDto);

            //    _logger.LogInformation($"Hat başarıyla güncellendi. ID: {id}");

            //    return Ok(new ApiResponse<object>
            //    {
            //        Success = true,
            //        Message = "Hat başarıyla güncellendi",
            //        Data = null
            //    });
            //}
            //catch (InvalidOperationException ex)
            //{
            //    _logger.LogWarning(ex, "Hat güncellenirken işlem hatası");
            //    return Conflict(new ApiResponse<object>
            //    {
            //        Success = false,
            //        Message = ex.Message,
            //        Data = null
            //    });
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "Hat güncellenirken hata oluştu");
            //    return StatusCode(500, new ApiResponse<object>
            //    {
            //        Success = false,
            //        Message = "Hat güncellenirken bir hata oluştu",
            //        Data = null
            //    });
            //}
            try
            {
                if (req is null || req.Line is null || req.User is null)
                {
                    _logger.LogWarning("Geçersiz istek: null alanlar var.");
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Geçersiz veri",
                        Data = null
                    });
                }

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Geçersiz model durumu");
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Geçersiz veri",
                        Data = ModelState
                    });
                }

                if (id != req.Line.Id)
                {
                    _logger.LogWarning($"URL ID ({id}) ile body ID ({req.Line.Id}) eşleşmiyor");
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "URL ID ile body ID eşleşmiyor",
                        Data = null
                    });
                }

                _logger.LogInformation($"Hat güncelleniyor. ID: {id}");

                // Hat var mı?
                if (!_serviceManager.lineService.Exists(id))
                {
                    _logger.LogWarning($"ID: {id} olan hat bulunamadı");
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = $"ID: {id} olan hat bulunamadı",
                        Data = null
                    });
                }

                // Body'den gelen AppUser'ı aynen kullanma; sadece Id ile DB'den doğrula
                var userFromDb = _db.Users.Find(req.User.Id); // ApplicationDbContext : IdentityDbContext<AppUser, ..., Guid>
                if (userFromDb is null)
                {
                    _logger.LogWarning($"Kullanıcı bulunamadı. UserId: {req.User.Id}");
                    return Unauthorized(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Kullanıcı bulunamadı.",
                        Data = null
                    });
                }

                // Servise hem DTO'yu hem AppUser'ı gönder
                _serviceManager.lineService.Update(req.Line, userFromDb);

                _logger.LogInformation($"Hat başarıyla güncellendi. ID: {id}");

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Hat başarıyla güncellendi",
                    Data = null
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Hat güncellenirken işlem hatası");
                return Conflict(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hat güncellenirken hata oluştu");
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Hat güncellenirken bir hata oluştu",
                    Data = null
                });
            }

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLine(int id, [FromBody] AppUser user)
        {
            //try
            //{
            //    _logger.LogInformation($"Hat siliniyor. ID: {id}");

            //    // Hat var mı kontrol et
            //    if (!_serviceManager.lineService.Exists(id))
            //    {
            //        _logger.LogWarning($"ID: {id} olan hat bulunamadı");
            //        return NotFound(new ApiResponse<object>
            //        {
            //            Success = false,
            //            Message = $"ID: {id} olan hat bulunamadı",
            //            Data = null
            //        });
            //    }

            //    _serviceManager.lineService.Delete(id,user);

            //    _logger.LogInformation($"Hat başarıyla silindi. ID: {id}");

            //    return Ok(new ApiResponse<object>
            //    {
            //        Success = true,
            //        Message = "Hat başarıyla silindi",
            //        Data = null
            //    });
            //}
            //catch (InvalidOperationException ex)
            //{
            //    _logger.LogWarning(ex, "Hat silinirken işlem hatası");
            //    return Conflict(new ApiResponse<object>
            //    {
            //        Success = false,
            //        Message = ex.Message,
            //        Data = null
            //    });
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "Hat silinirken hata oluştu");
            //    return StatusCode(500, new ApiResponse<object>
            //    {
            //        Success = false,
            //        Message = "Hat silinirken bir hata oluştu",
            //        Data = null
            //    });
            //}
            try
            {
                if (user is null || user.Id == Guid.Empty)
                    return BadRequest(new ApiResponse<object> { Success=false, Message="Geçersiz kullanıcı.", Data=null });

                _logger.LogInformation("Hat siliniyor. ID: {Id}", id);

                if (!_serviceManager.lineService.Exists(id))
                    return NotFound(new ApiResponse<object> { Success=false, Message=$"ID: {id} olan hat bulunamadı", Data=null });

                // Güvenlik: Body'den gelen AppUser'ı olduğu gibi kullanma—yalnızca Id ile DB'den doğrula
                var userFromDb = _db.Users.Find(user.Id); // ApplicationDbContext : IdentityDbContext<AppUser, ..., Guid>
                if (userFromDb is null)
                    return Unauthorized(new ApiResponse<object> { Success=false, Message="Kullanıcı bulunamadı.", Data=null });

                _serviceManager.lineService.Delete(id, userFromDb);

                _logger.LogInformation("Hat başarıyla silindi. ID: {Id}", id);
                return Ok(new ApiResponse<object> { Success=true, Message="Hat başarıyla silindi", Data=null });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Hat silinirken işlem hatası");
                return Conflict(new ApiResponse<object> { Success=false, Message=ex.Message, Data=null });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hat silinirken hata oluştu");
                return StatusCode(500, new ApiResponse<object> { Success=false, Message="Hat silinirken bir hata oluştu", Data=null });
            }

        }

    }
}
