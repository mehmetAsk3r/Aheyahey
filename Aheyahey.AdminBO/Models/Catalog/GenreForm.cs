using System.ComponentModel.DataAnnotations;

namespace Aheyahey.AdminBO.Models.Catalog;

public sealed class GenreForm
{
    public int? Id { get; set; }
    [Required(ErrorMessage = "Tür adı girin."), StringLength(100)]
    public string Name { get; set; } = "";
}
