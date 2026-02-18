using System;
using BepInEx.Configuration;

namespace SubnauticaNight
{
    /// <summary>
    /// Глобальное состояние мутности воды: от минимума до максимума с шагом по таймеру (StepIntervalSeconds).
    /// </summary>
    public static class MurkinessState
    {
        /// <summary>Минимальная мутность (0 = прозрачная вода).</summary>
        public const float MinMurkiness = 0f;

        /// <summary>Максимальная мутность (200 = максимум в игре).</summary>
        public const float MaxMurkiness = 200f;

        /// <summary>Интервал между шагами затемнения (секунды).</summary>
        public static float StepIntervalSeconds { get; set; } = 1f;

        /// <summary>Приращение мутности за один шаг (до достижения максимума).</summary>
        public const float StepAmount = 10f;

        private static float _currentMurkiness = MinMurkiness;
        private static float _accumulatedTime;
        private static ConfigEntry<float>? _configDisplay;

        /// <summary>Текущая мутность воды (0..200).</summary>
        public static float CurrentMurkiness => _currentMurkiness;

        /// <summary>Установить текущую мутность (например, при изменении ползунка в настройках).</summary>
        public static void SetCurrentMurkiness(float value)
        {
            _currentMurkiness = Math.Min(MaxMurkiness, Math.Max(MinMurkiness, value));
            if (_configDisplay != null)
                _configDisplay.Value = _currentMurkiness;
        }

        /// <summary>Привязать ConfigEntry для отображения текущей мутности в настройках (ползунок).</summary>
        public static void SetDisplayConfig(ConfigEntry<float> entry)
        {
            _configDisplay = entry;
            _configDisplay.Value = _currentMurkiness;
        }

        /// <summary>Сброс при загрузке мира (начало с минимума).</summary>
        public static void Reset()
        {
            _currentMurkiness = MinMurkiness;
            _accumulatedTime = 0f;
            if (_configDisplay != null)
                _configDisplay.Value = _currentMurkiness;
        }

        /// <summary>Обновить состояние. Вызывать из Update с deltaTime. Возвращает true, если был выполнен шаг затемнения.</summary>
        public static bool Advance(float deltaTime)
        {
            if (_currentMurkiness >= MaxMurkiness)
                return false;

            _accumulatedTime += deltaTime;
            if (_accumulatedTime < StepIntervalSeconds)
                return false;

            _accumulatedTime -= StepIntervalSeconds;
            _currentMurkiness = Math.Min(_currentMurkiness + StepAmount, MaxMurkiness);

            if (_configDisplay != null)
                _configDisplay.Value = _currentMurkiness;

            return true;
        }
    }
}
