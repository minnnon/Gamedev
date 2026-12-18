// ============================================================
// Проєкт:      Sector 7 («Сектор 7»), лабораторні роботи № 2–9
// Дисципліна:  «C# Unity для написання ігор», ЧДТУ
// Розробник:   Дробілко Владислав, група ПЗ-25
// Email:       v.s.drobilko.fitis25@chdtu.edu.ua
// Дата:        13.11.2026
// Файл:        Assets/Scripts/Battery.cs
// ============================================================

using UnityEngine;

// Батарея (енергоелемент): при дотику гравця додається до лічильника і зникає.
public class Battery : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.AddBattery();
            }
            if (AudioManager.instance != null)
            {
                AudioManager.instance.Play(AudioManager.instance.pickupSound);
            }

            Destroy(gameObject);
        }
    }
}
