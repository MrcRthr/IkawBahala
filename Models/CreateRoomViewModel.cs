using System.ComponentModel.DataAnnotations;

namespace IkawBahala.Models;

// CREATE ROOM FORM
// parehong filters sa solo, plus kung ilang tao ang pwedeng mag-join
public class CreateRoomViewModel : FilterViewModel
{
    [Range(2, 10, ErrorMessage = "Pick 2 to 10 people.")]
    [Display(Name = "Group size (including you)")]
    public int MaxMembers { get; set; } = 4;
}
