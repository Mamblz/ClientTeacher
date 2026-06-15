using System;
using System.Collections.Generic;

namespace ClientTeacher.Models;

/// <summary>
/// Уроки внутри модуля
/// </summary>
public partial class Lesson
{
    public int Id { get; set; }

    /// <summary>
    /// Ссылка на модуль
    /// </summary>
    public int ModuleId { get; set; }

    /// <summary>
    /// Название урока
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// Тип контента (text/video/code)
    /// </summary>
    public string? ContentType { get; set; }

    /// <summary>
    /// Содержимое урока (текст, код)
    /// </summary>
    public string? Content { get; set; }

    /// <summary>
    /// Ссылка на видео (YouTube/Vimeo)
    /// </summary>
    public string? VideoUrl { get; set; }

    /// <summary>
    /// Порядковый номер урока
    /// </summary>
    public int OrderIndex { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<LessonProgress> LessonProgresses { get; set; } = new List<LessonProgress>();

    public virtual Module Module { get; set; } = null!;
}
