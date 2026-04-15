using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class Timeline
{
    private readonly List<TimelineEntry> _entries = new();

    public Timeline At(float seconds, Func<Task> action)
    {
        _entries.Add(new TimelineEntry(seconds, action));
        return this;
    }

    public async Task Play(CancellationToken token = default)
    {
        // Сортируем по времени старта
        _entries.Sort((a, b) => a.StartTime.CompareTo(b.StartTime));

        var running = new List<Task>();
        float elapsed = 0f;
        int nextIndex = 0;

        while (nextIndex < _entries.Count || running.Count > 0)
        {
            token.ThrowIfCancellationRequested();

            // Запускаем все действия, чьё время пришло
            while (nextIndex < _entries.Count
                   && _entries[nextIndex].StartTime <= elapsed)
            {
                running.Add(_entries[nextIndex].Action());
                nextIndex++;
            }

            // Убираем завершённые
            running.RemoveAll(t => t.IsCompleted);

            elapsed += Time.deltaTime;
            await Task.Yield();
        }
    }

    private readonly struct TimelineEntry
    {
        public readonly float StartTime;
        public readonly Func<Task> Action;

        public TimelineEntry(float startTime, Func<Task> action)
        {
            StartTime = startTime;
            Action = action;
        }
    }
}