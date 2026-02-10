namespace edu.aramco.aspnet.api.Models.Requests;

using System.ComponentModel.DataAnnotations;



public class CreateUserRequestModel
{
    [Required(ErrorMessage = "Please enter your first name")]
    [StringLength(20, ErrorMessage = "20 chars are allowed")]
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    [Required]
    [RangeAttribute(1, 200, ErrorMessage = "Age must be between 1 and 200")]
    public int Age { get; set; }

    [Required]
    [RegularExpression("^(M|F|f|m)$")]
    public char Gender { get; set; }
}

