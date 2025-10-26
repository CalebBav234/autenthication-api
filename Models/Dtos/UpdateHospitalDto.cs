using System.ComponentModel.DataAnnotations;

namespace Autenthication.Models.Dtos
{
    public record UpdateHospitalDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public string Name { get; init; }

        public string Address { get; init; }

        public int Type { get; init; }
    }
}