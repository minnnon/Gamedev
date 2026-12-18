// ============================================================
// Проєкт:      Crypt3D («Склеп трьох рун»), лабораторні роботи № 10–17
// Дисципліна:  «C# Unity для написання ігор», ЧДТУ
// Розробник:   Дробілко Владислав, група ПЗ-25
// Email:       v.s.drobilko.fitis25@chdtu.edu.ua
// Дата:        20.11.2026
// Файл:        Assets/_Project/Scripts/Inventory/ItemData.cs
// ============================================================

using UnityEngine;

public enum ItemType { Potion, Rune, Coin, Relic }

// Опис предмета як ассет (ScriptableObject): дані лежать у проєкті, а не в сцені.
[CreateAssetMenu(fileName = "Item", menuName = "Crypt/Item")]
public class ItemData : ScriptableObject
{
    public string displayName = "Предмет";
    public ItemType type;
    [TextArea] public string description;
    public int healAmount;              // скільки HP відновлює (для зілля)
    public Color color = Color.white;   // колір значка в HUD (лаба 16)
    public GameObject pickupPrefab;     // як предмет виглядає на землі
}
