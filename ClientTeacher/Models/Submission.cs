using System;
using System.Collections.Generic;

namespace ClientTeacher.Models;

/// <summary>
/// Выполненные задания студентов
/// </summary>
public partial class Submission
{
    public int Id { get; set; }

    /// <summary>
    /// Студент
    /// </summary>
    public int StudentId { get; set; }

    /// <summary>
    /// Задание
    /// </summary>
    public int AssignmentId { get; set; }

    /// <summary>
    /// Ответ студента (текст/код/JSON)
    /// </summary>
    public string? Answer { get; set; }

    /// <summary>
    /// Набранные баллы
    /// </summary>
    public int? Score { get; set; }

    /// <summary>
    /// Комментарий наставника
    /// </summary>
    public string? Feedback { get; set; }

    /// <summary>
    /// Статус: pending/approved/rejected
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Дата сдачи
    /// </summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>
    /// Дата проверки
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// Проверивший наставник
    /// </summary>
    public int? ReviewedBy { get; set; }

    public virtual Assignment Assignment { get; set; } = null!;

    public virtual User? ReviewedByNavigation { get; set; }

    public virtual User Student { get; set; } = null!;
}
