using System;
using System.Collections.Generic;

namespace ClientTeacher.Models;

/// <summary>
/// Личные сообщения между студентами и наставниками
/// </summary>
public partial class Message
{
    public int Id { get; set; }

    /// <summary>
    /// Отправитель
    /// </summary>
    public int SenderId { get; set; }

    /// <summary>
    /// Получатель
    /// </summary>
    public int RecipientId { get; set; }

    /// <summary>
    /// Текст сообщения
    /// </summary>
    public string Message1 { get; set; } = null!;

    /// <summary>
    /// Ссылка на прикреплённый файл
    /// </summary>
    public string? FileUrl { get; set; }

    /// <summary>
    /// Прочитано ли сообщение
    /// </summary>
    public bool? IsRead { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User Recipient { get; set; } = null!;

    public virtual User Sender { get; set; } = null!;
}
