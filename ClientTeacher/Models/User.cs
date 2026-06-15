using System;
using System.Collections.Generic;

namespace ClientTeacher.Models;

/// <summary>
/// Пользователи системы (администраторы, наставники, студенты)
/// </summary>
public partial class User
{
    public int Id { get; set; }

    /// <summary>
    /// Email для входа и уведомлений
    /// </summary>
    public string Email { get; set; } = null!;

    /// <summary>
    /// Хеш пароля (bcrypt)
    /// </summary>
    public string PasswordHash { get; set; } = null!;

    /// <summary>
    /// Полное имя пользователя
    /// </summary>
    public string FullName { get; set; } = null!;

    /// <summary>
    /// Ссылка на роль
    /// </summary>
    public int RoleId { get; set; }

    /// <summary>
    /// Группа студента (только для студентов)
    /// </summary>
    public int? GroupId { get; set; }

    /// <summary>
    /// Активен ли пользователь
    /// </summary>
    public bool? IsActive { get; set; }

    /// <summary>
    /// Дата регистрации
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// Дата последнего обновления
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    public virtual Group? Group { get; set; }

    public virtual ICollection<LessonProgress> LessonProgresses { get; set; } = new List<LessonProgress>();

    public virtual ICollection<Message> MessageRecipients { get; set; } = new List<Message>();

    public virtual ICollection<Message> MessageSenders { get; set; } = new List<Message>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<Submission> SubmissionReviewedByNavigations { get; set; } = new List<Submission>();

    public virtual ICollection<Submission> SubmissionStudents { get; set; } = new List<Submission>();
}
