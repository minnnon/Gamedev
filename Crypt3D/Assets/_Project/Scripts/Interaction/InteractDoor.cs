// ============================================================
// Проєкт:      Crypt3D («Склеп трьох рун»), лабораторні роботи № 10–17
// Дисципліна:  «C# Unity для написання ігор», ЧДТУ
// Розробник:   Дробілко Владислав, група ПЗ-25
// Email:       v.s.drobilko.fitis25@chdtu.edu.ua
// Дата:        14.11.2026
// Файл:        Assets/_Project/Scripts/Interaction/InteractDoor.cs
// ============================================================

using UnityEngine;

// Двері, які гравець відчиняє й зачиняє клавішею E.
[RequireComponent(typeof(Door))]
public class InteractDoor : MonoBehaviour, IInteractable
{
    private Door door;

    public string Prompt => door != null && door.IsOpen ? "Зачинити двері" : "Відчинити двері";

    private void Awake()
    {
        door = GetComponent<Door>();
    }

    public void Interact(GameObject interactor)
    {
        door.SetOpen(!door.IsOpen);
    }
}
