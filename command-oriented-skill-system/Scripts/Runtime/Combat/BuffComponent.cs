using System;
using System.Collections.Generic;
using System.Linq;
using SkillSystem.Runtime.Commands;

namespace SkillSystem.Runtime.Combat
{
    public sealed class BuffComponent
    {
        // 버프 커맨드가 언제 끝날지 저장해둠
        private readonly Dictionary<string, float> _endsAt
            = new Dictionary<string, float>(StringComparer.Ordinal);

        public void Apply(
            ApplyBuffCommand command,
            float now)
        {
            if (command.DurationSeconds <= 0)
            {
                throw new InvalidOperationException(
                    $"Invalid buff duration {command.BuffId}");
            }

            _endsAt[command.BuffId] = now + command.DurationSeconds;
        }

        public bool Has(string buffId, float now)
        {
            float endsAt;
            return _endsAt.TryGetValue(buffId, out endsAt) &&
                   endsAt > now;
        }

        public void Tick(float now)
        {
            var expiredIds =
                _endsAt.Where(pair => pair.Value < now)
                    .Select(pair => pair.Key)
                    .ToArray();

            foreach (var buffId in expiredIds)
            {
                _endsAt.Remove(buffId);
            }
        }
    }
}