// ============================================================
// Проєкт:      Crypt3D («Склеп трьох рун»), лабораторні роботи № 10–17
// Дисципліна:  «C# Unity для написання ігор», ЧДТУ
// Розробник:   Дробілко Владислав, група ПЗ-25
// Email:       v.s.drobilko.fitis25@chdtu.edu.ua
// Дата:        14.11.2026
// Файл:        Assets/_Project/Scripts/Interaction/Pushable.cs
// ============================================================

using UnityEngine;

// Позначка: цей фізичний об'єкт гравець може штовхати.
[RequireComponent(typeof(Rigidbody))]
public class Pushable : MonoBehaviour
{
    [SerializeField] private float resistance = 1f;   // що більше — то важче штовхати

    public float Resistance => Mathf.Max(0.1f, resistance);
}
