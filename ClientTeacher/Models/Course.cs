using System;
using System.Collections.Generic;

namespace ClientTeacher.Models;

/// <summary>
/// Образовательные курсы
/// </summary>
public partial class Course
{
    public int Id { get; set; }

    /// <summary>
    /// Название курса
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// Описание курса
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Опубликован ли курс (доступен студентам)
    /// </summary>
    public bool? IsPublished { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

    public virtual ICollection<Module> Modules { get; set; } = new List<Module>();
}
