// ============================================================
// Проєкт:      Crypt3D («Склеп трьох рун»), лабораторні роботи № 10–17
// Дисципліна:  «C# Unity для написання ігор», ЧДТУ
// Розробник:   Дробілко Владислав, група ПЗ-25
// Email:       v.s.drobilko.fitis25@chdtu.edu.ua
// Дата:        21.11.2026
// Файл:        Assets/_Project/Scripts/Enemies/BossWin.cs
// ============================================================

using System.Collections;
using UnityEngine;

// Висить на фінальному босі: коли він помирає — фінальний текст, а після нього перемога.
[RequireComponent(typeof(Health))]
public class BossWin : MonoBehaviour
{
    [SerializeField, TextArea(2, 6)] private string finalText;
    [SerializeField] private float delay = 2.5f;     // дати програтися анімації смерті

    private Health health;

    private void Awake() { health = GetComponent<Health>(); }
    private void OnEnable() { health.Died += OnDied; }
    private void OnDisable() { health.Died -= OnDied; }

    private void OnDied() { StartCoroutine(Finish()); }

    private IEnumerator Finish()
    {
        yield return new WaitForSeconds(delay);
        // Показуємо текст; коли гравець закриє — перемога
        if (!NoteUI.Show("Кінець", finalText, () => GameManager.Instance.Win()))
            GameManager.Instance.Win();
    }
}
