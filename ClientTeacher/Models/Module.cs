using System;
using System.Collections.Generic;

namespace ClientTeacher.Models;

/// <summary>
/// Модули (разделы) внутри курса
/// </summary>
public partial class Module
{
    public int Id { get; set; }

    /// <summary>
    /// Ссылка на курс
    /// </summary>
    public int CourseId { get; set; }

    /// <summary>
    /// Название модуля
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// Порядковый номер модуля
    /// </summary>
    public int OrderIndex { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
