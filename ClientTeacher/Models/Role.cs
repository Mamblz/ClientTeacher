using System;
using System.Collections.Generic;

namespace ClientTeacher.Models;

/// <summary>
/// Справочник ролей пользователей
/// </summary>
public partial class Role
{
    public int Id { get; set; }

    /// <summary>
    /// Название роли (admin, mentor, student)
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// Описание роли
    /// </summary>
    public string? Description { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
