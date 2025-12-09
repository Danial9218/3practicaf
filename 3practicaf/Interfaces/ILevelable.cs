using System;

namespace _2practica.Interfaces
{
    // Интерфейс для получения опыта и уровней
    public interface ILevelable
    {
        int Level { get; }
        double Experience { get; }
        void GainExperience(double exp);
        void LevelUp();
    }
}