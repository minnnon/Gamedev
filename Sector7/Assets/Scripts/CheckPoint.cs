// ============================================================
// Проєкт:      Sector 7 («Сектор 7»), лабораторні роботи № 2–9
// Дисципліна:  «C# Unity для написання ігор», ЧДТУ
// Розробник:   Дробілко Владислав, група ПЗ-25
// Email:       v.s.drobilko.fitis25@chdtu.edu.ua
// Дата:        13.11.2026
// Файл:        Assets/Scripts/CheckPoint.cs
// ============================================================

using UnityEngine;

// Чекпоінт: коли гравець проходить через тригер, тут стає його нова точка відродження.
public class CheckPoint : MonoBehaviour
{
    private bool activated = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Player"))
        {
            PlayerHealth health = collision.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.SetSpawnPoint(transform.position);
                if (!activated)
                {
                    activated = true;
                    if (GameManager.instance != null)
                    {
                        GameManager.instance.ShowMessage("Чекпоінт збережено");
                    }
                }
            }
        }
    }
}
