using System;
using System.Collections.Generic;
using System.Linq;

namespace SkillSystem.Runtime.Combat
{
    public sealed class ResourcePool
    {
        // key: Pending Token, value: amount
        private readonly Dictionary<long, int> _reservations = new();

        public ResourcePool(int current, int maximum)
        {
            Current = current;
            Maximum = maximum;
        }
        
        public int Current { get; private set; }
        public int Maximum { get; }

        public int Reserved => _reservations.Values.Sum();
        public int Available => Current - Reserved;
        public bool IsReservedBy(long token) => _reservations.ContainsKey(token);

        public bool TryReserve(long token, int amount)
        {
            if (amount < 0)
            {
                return false;
            }

            if (_reservations.ContainsKey(token))
            {
                return false;
            }

            if (Available < amount)
            {
                return false;
            }
            
            _reservations.Add(token, amount);
            return true;
        }

        // 예약된 자원(마나 등)을 실제로 소비하는 지점
        public bool Commit(long token)
        {
            int amount;
            if (!_reservations.TryGetValue(token, out amount))
            {
                return false;
            }

            if (Current < amount)
            {
                return false;
            }

            _reservations.Remove(token);
            Current -= amount;
            return true;
        }

        public void Release(long token)
        {
            _reservations.Remove(token);
        }

        public void Restore(int amount)
        {
            Current = Math.Clamp(Current + amount, 0, Maximum);
        }
    }
}