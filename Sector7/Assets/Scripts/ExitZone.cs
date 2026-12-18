// ============================================================
// Проєкт:      Sector 7 («Сектор 7»), лабораторні роботи № 2–9
// Дисципліна:  «C# Unity для написання ігор», ЧДТУ
// Розробник:   Дробілко Владислав, група ПЗ-25
// Email:       v.s.drobilko.fitis25@chdtu.edu.ua
// Дата:        12.11.2026
// Файл:        Assets/Scripts/ExitZone.cs
// ============================================================

using UnityEngine;

// Зона виходу за гермодверима (Is Trigger): з усіма батареями — перемога.
public class ExitZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player") || GameManager.instance == null)
        {
            return;
        }


        if (GameManager.instance.AllBatteriesCollected)
        {
            GameManager.instance.Win();
        }
        else
        {

            GameManager.instance.ShowMessage("Шлюз знеструмлено. Знайди всі енергоелементи!");
        }

    }
}
