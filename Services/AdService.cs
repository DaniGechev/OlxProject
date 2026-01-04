using olx.Data;
using olx.Data.Models;
using olx.DTOs;
using System.Collections.Generic;
using System.Linq;

namespace olx.Services
{
    public class AdService
    {
        private readonly OlxDbContext db;

        public AdService()
        {
            this.db = new OlxDbContext();
        }

        public void AddAd(AddDto dto)
        {
            var ad = new Ad
            {
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                CategoryId = 1 
            };

            db.Ads.Add(ad);
            db.SaveChanges();
        }

        public List<Ad> GetAllAds()
        {
            return db.Ads.ToList();
        }
    }
}