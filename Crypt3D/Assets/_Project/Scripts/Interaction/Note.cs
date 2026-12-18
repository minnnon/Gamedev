// ============================================================
// Проєкт:      Crypt3D («Склеп трьох рун»), лабораторні роботи № 10–17
// Дисципліна:  «C# Unity для написання ігор», ЧДТУ
// Розробник:   Дробілко Владислав, група ПЗ-25
// Email:       v.s.drobilko.fitis25@chdtu.edu.ua
// Дата:        18.11.2026
// Файл:        Assets/_Project/Scripts/Interaction/Note.cs
// ============================================================

using UnityEngine;

// Записка (або табличка): по клавіші E відкриває панель з текстом. Прочитане зберігається.
public class Note : MonoBehaviour, IInteractable
{
    [SerializeField] private string title = "Записка";
    [SerializeField, TextArea(2, 6)] private string body;

    public bool IsRead { get; private set; }
    public string Prompt => "Прочитати";

    public void Interact(GameObject interactor)
    {
        if (!NoteUI.Show(title, body)) return;
        IsRead = true;
        Debug.Log($"[Note] Прочитано: {title}");
    }

    // Для завантаження збереження
    public void Restore() { IsRead = true; }
}
