using System;
using System.Collections.Generic;

namespace ClientTeacher.Models;

/// <summary>
/// Прогресс прохождения уроков студентами
/// </summary>
public partial class LessonProgress
{
    public int Id { get; set; }

    /// <summary>
    /// Студент
    /// </summary>
    public int StudentId { get; set; }

    /// <summary>
    /// Урок
    /// </summary>
    public int LessonId { get; set; }

    /// <summary>
    /// Завершён ли урок
    /// </summary>
    public bool? IsCompleted { get; set; }

    /// <summary>
    /// Дата завершения
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    public virtual Lesson Lesson { get; set; } = null!;

    public virtual User Student { get; set; } = null!;
}
