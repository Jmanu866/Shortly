using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Shortly.Domain.Entities
{
    [Table("Links")]
    [Index(nameof(ShortlyUrl), IsUnique = true)]
    public class Link
    {
        [Key]
        public long Id { get; private set; }

        [Required]
        [MaxLength(32)]
        public string Url { get; private set; } = null!;

        [Required]
        [MaxLength(32)]
        public string ShortlyUrl { get; private set; } = null!;

        [Required]
        public int Clicks { get; private set; }

        [ForeignKey(nameof(User))]
        public long UserId { get; private set; } 

        public User User { get; private set; } = null!;

        private Link()
        {
        }

        public Link(string url, string shortlyUrl, long userId)
        {
            Url = string.IsNullOrWhiteSpace(url) 
            ? throw new ArgumentException("URL is required.", nameof(url)) 
            : url;

            ShortlyUrl = string.IsNullOrWhiteSpace(shortlyUrl) 
            ? throw new ArgumentException("Shortly URL is required.", nameof(shortlyUrl)) 
            : shortlyUrl;
            UserId = userId > 0 
            ? userId 
            : throw new ArgumentOutOfRangeException(nameof(userId), "User ID must be greater than zero.");
            Clicks = 0;
        }

        public void IncrementClicks() => Clicks++;
        


    }
}