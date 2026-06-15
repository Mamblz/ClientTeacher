using System;
using System.Collections.Generic;

namespace ClientTeacher.Models;

/// <summary>
/// Учебные группы студентов
/// </summary>
public partial class Group
{
    public int Id { get; set; }

    /// <summary>
    /// Название группы (например, Python-март)
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// Описание группы
    /// </summary>
    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
