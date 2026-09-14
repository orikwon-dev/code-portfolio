using System;
using System.Collections.Generic;

namespace SkillSystem.Runtime.Commands
{
    public sealed class CombatCommandQueue
    {
        private readonly Queue<CombatCommand> _pending =
            new Queue<CombatCommand>();

        public void Enqueue(CombatCommand command)
        {
            _pending.Enqueue(command);
        }

        public int Drain(
            ICombatCommandHandler handler,
            int maximumCommands)
        {
            // maximumCommands: 한 프레임에 처리할 최대 커맨드 수. 잘못된 코드가 커맨드를 끊임 없이 만들어내면 한 프레임 안에서 무한 루프처럼 동작할 수 있는데, 이를 방지하기 위한 값이다.
            if(maximumCommands <= 0)
                throw new ArgumentOutOfRangeException(nameof(maximumCommands));
            
            var processed = 0;
            CombatCommand command;
            while (processed < maximumCommands 
                   && _pending.TryDequeue(out command))
            {
                handler.Handle(command);
                processed++;
            }

            if (_pending.Count > 0)
            {
                throw new InvalidOperationException(
                    "Command limit exceeded in on frame.");
            }
            
            return processed;
        }
    }

    public interface ICombatCommandHandler
    {
        void Handle(CombatCommand command);
    }
}