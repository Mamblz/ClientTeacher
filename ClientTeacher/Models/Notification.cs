using System;
using System.Collections.Generic;

namespace ClientTeacher.Models;

/// <summary>
/// Уведомления для пользователей
/// </summary>
public partial class Notification
{
    public int Id { get; set; }

    /// <summary>
    /// Получатель
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Заголовок уведомления
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// Текст уведомления
    /// </summary>
    public string Message { get; set; } = null!;

    /// <summary>
    /// Тип уведомления
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// Прочитано ли
    /// </summary>
    public bool? IsRead { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
