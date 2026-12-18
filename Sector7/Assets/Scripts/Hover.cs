// ============================================================
// Проєкт:      Sector 7 («Сектор 7»), лабораторні роботи № 2–9
// Дисципліна:  «C# Unity для написання ігор», ЧДТУ
// Розробник:   Дробілко Владислав, група ПЗ-25
// Email:       v.s.drobilko.fitis25@chdtu.edu.ua
// Дата:        13.11.2026
// Файл:        Assets/Scripts/Hover.cs
// ============================================================

using UnityEngine;

// Декор: предмет плавно гойдається вгору-вниз (батареї).
public class Hover : MonoBehaviour
{
    public float height = 0.12f;   // Амплітуда, клітинок
    public float speed = 2f;       // Швидкість коливання

    private Vector3 startPos;
    private float phase;           // Зсув, щоб батареї гойдались не синхронно

    void Start()
    {
        startPos = transform.localPosition;
        phase = Random.value * 6f;
    }

    void Update()
    {
        transform.localPosition = startPos + Vector3.up * Mathf.Sin(Time.time * speed + phase) * height;
    }
}
