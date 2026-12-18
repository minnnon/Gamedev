// ============================================================
// Проєкт:      Sector 7 («Сектор 7»), лабораторні роботи № 2–9
// Дисципліна:  «C# Unity для написання ігор», ЧДТУ
// Розробник:   Дробілко Владислав, група ПЗ-25
// Email:       v.s.drobilko.fitis25@chdtu.edu.ua
// Дата:        13.11.2026
// Файл:        Assets/Scripts/Terminal.cs
// ============================================================

using UnityEngine;

public class Terminal : MonoBehaviour
{
    [TextArea(3, 6)] public string noteText;        
    public float showTime = 4f;        
    private bool activated = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {    if(!activated)
            {
                if (GameManager.instance != null)
                {
                    GameManager.instance.ShowMessage(noteText, showTime);
                    activated = true;
                }
            } 
        }
    }
 }

