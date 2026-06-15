using System;
using System.Collections.Generic;

namespace ClientTeacher.Models;

/// <summary>
/// Тесты и практические задания
/// </summary>
public partial class Assignment
{
    public int Id { get; set; }

    /// <summary>
    /// Ссылка на курс
    /// </summary>
    public int CourseId { get; set; }

    /// <summary>
    /// Название задания
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// Описание задания
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Тип: test или code_task
    /// </summary>
    public string AssignmentType { get; set; } = null!;

    /// <summary>
    /// Максимальный балл
    /// </summary>
    public int MaxScore { get; set; }

    /// <summary>
    /// Ограничение по времени (минуты)
    /// </summary>
    public int? TimeLimitMinutes { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual ICollection<Submission> Submissions { get; set; } = new List<Submission>();
}
