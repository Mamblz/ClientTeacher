using System;
using System.Collections.Generic;

namespace ClientTeacher.Models;

/// <summary>
/// Вопросы тестов
/// </summary>
public partial class Question
{
    public int Id { get; set; }

    /// <summary>
    /// Ссылка на тест
    /// </summary>
    public int AssignmentId { get; set; }

    /// <summary>
    /// Текст вопроса
    /// </summary>
    public string QuestionText { get; set; } = null!;

    /// <summary>
    /// Тип вопроса (single/multiple/open)
    /// </summary>
    public string QuestionType { get; set; } = null!;

    /// <summary>
    /// Баллы за вопрос
    /// </summary>
    public int Points { get; set; }

    /// <summary>
    /// Порядковый номер вопроса
    /// </summary>
    public int OrderIndex { get; set; }

    public virtual ICollection<AnswerOption> AnswerOptions { get; set; } = new List<AnswerOption>();

    public virtual Assignment Assignment { get; set; } = null!;
}
