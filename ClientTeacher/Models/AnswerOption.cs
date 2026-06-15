using System;
using System.Collections.Generic;

namespace ClientTeacher.Models;

/// <summary>
/// Варианты ответов для вопросов
/// </summary>
public partial class AnswerOption
{
    public int Id { get; set; }

    /// <summary>
    /// Ссылка на вопрос
    /// </summary>
    public int QuestionId { get; set; }

    /// <summary>
    /// Текст варианта ответа
    /// </summary>
    public string OptionText { get; set; } = null!;

    /// <summary>
    /// Является ли вариант правильным
    /// </summary>
    public bool? IsCorrect { get; set; }

    public virtual Question Question { get; set; } = null!;
}
