// ============================================================
// Проєкт:      Crypt3D («Склеп трьох рун»), лабораторні роботи № 10–17
// Дисципліна:  «C# Unity для написання ігор», ЧДТУ
// Розробник:   Дробілко Владислав, група ПЗ-25
// Email:       v.s.drobilko.fitis25@chdtu.edu.ua
// Дата:        14.11.2026
// Файл:        Assets/_Project/Scripts/Core/ItemDatabase.cs
// ============================================================

using System.Collections.Generic;
using UnityEngine;

// Довідник усіх предметів гри: за іменем ассета повертає ItemData.
// Потрібен для завантаження збереження (у JSON лежить лише ім'я предмета).
// Ассет лежить у папці Resources, тому завантажується з коду за іменем.
[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Crypt/Item Database")]
public class ItemDatabase : ScriptableObject
{
    public List<ItemData> items = new List<ItemData>();

    private static ItemDatabase cached;

    public static ItemDatabase Get()
    {
        if (cached == null) cached = Resources.Load<ItemDatabase>("ItemDatabase");
        return cached;
    }

    public ItemData Find(string assetName)
    {
        return items.Find(i => i != null && i.name == assetName);
    }
}
