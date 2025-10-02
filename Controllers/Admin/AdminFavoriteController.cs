    using Boolmify.Dtos.Favorite;
    using Boolmify.Interfaces.ADminRepository;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    namespace Boolmify.Controllers;
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminFavoriteController:ControllerBase
    {
        private readonly IAdminFavoriteService _favoriteService;

        public AdminFavoriteController(IAdminFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        [HttpGet("GetAllFavorites")]
        public async Task<ActionResult<IEnumerable<FavoriteDto>>> GetAllFavoritesAsync([FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var favorites = await _favoriteService.GetAllFavoritesAsync(pageNumber, pageSize);
            return Ok(favorites);
        }

        [HttpGet("{ProductId}")]
        public async Task<ActionResult<IEnumerable<FavoriteDto>>> GetFavoriteAsync(int productId)
        {
            var favorite = await _favoriteService.GetFavoritesByProductAsync(productId);
            return Ok(favorite);
        }
        
    }