// ============================================================
// Проєкт:      Crypt3D («Склеп трьох рун»), лабораторні роботи № 10–17
// Дисципліна:  «C# Unity для написання ігор», ЧДТУ
// Розробник:   Дробілко Владислав, група ПЗ-25
// Email:       v.s.drobilko.fitis25@chdtu.edu.ua
// Дата:        14.11.2026
// Файл:        Assets/_Project/Scripts/Interaction/IInteractable.cs
// ============================================================

using UnityEngine;

// Контракт для всього, з чим гравець взаємодіє клавішею E (скриня, важіль тощо).
public interface IInteractable
{
    string Prompt { get; }                  // текст підказки для HUD (лаба 16)
    void Interact(GameObject interactor);
}
