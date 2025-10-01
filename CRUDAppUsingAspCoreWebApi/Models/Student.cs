using System;
using System.ComponentModel.DataAnnotations;

namespace CRUDAppUsingAspCoreWebApi.Models;

public class Student
{
    public long Id { get; set; }

    [Required]

    public string StudentName { get; set; }
    [Required]

    public string StudentGender { get; set; }
    [Required]

    public long Age { get; set; }
    [Required]

    public long Standard { get; set; }
    

}
