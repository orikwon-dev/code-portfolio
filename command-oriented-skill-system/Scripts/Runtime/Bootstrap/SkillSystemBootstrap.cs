using System;
using System.Collections.Generic;
using System.Linq;
using SkillSystem.Runtime.Combat;
using UnityEngine;
using SkillSystem.Runtime.Commands;
using SkillSystem.Runtime.Data;
using SkillSystem.Runtime.Execution;
using SkillSystem.Runtime.Movement;
using SkillSystem.Runtime.Skills;
using SkillSystem.Runtime.Targeting;
using SkillSystem.Runtime.Time;
using SkillSystem.Runtime.Units;

namespace SkillSystem.Runtime.Bootstrap
{
    public class SkillSystemBootstrap : MonoBehaviour
    {
        [SerializeField] private SkillDefinitionAsset[] _skillAssets = Array.Empty<SkillDefinitionAsset>();
        [SerializeField] private UnitActor[] _unitActors = Array.Empty<UnitActor>();
        [SerializeField] private MonoBehaviour _movementAdapterBehaviour;

        private CombatCommandQueue _commands;
        private CombatCommandHandler _handler;
        private SkillExecutor _executor;
        private SkillController _skills;
        private CombatUnitRepository _units;
        private SkillDeliveryService _deliveries;
        private MoveToCastController _moveToCast;
        private GameClock _clock;

        private void Awake()
        {
            _clock = new GameClock();

            var catalog = new ScriptableObjectSkillCatalog(_skillAssets);
            
            _units = new CombatUnitRepository();
            foreach (var actor in _unitActors)
            {
                var combatUnit = actor.CreateCombatUnit();
                actor.Initialize(combatUnit);
                _units.Add(combatUnit);
            }

            var movement = _movementAdapterBehaviour as IUnitMovementAdapter;
            if (movement == null)
            {
                throw new InvalidOperationException("a movement adapter required.");
            }

            _commands = new CombatCommandQueue();
            
            var sequence = new CombatSequence();
            
            _deliveries = new SkillDeliveryService();

            var effects = new SkillEffectResolver(sequence);

            _executor = new SkillExecutor(
                catalog, _deliveries, effects, _commands);

            _moveToCast = new MoveToCastController(
                _units, CreateWorldSnapshot, movement);

            var interrupter = new UnitCombatInterrupter(
                _units, _executor, _moveToCast);
            
            _handler = new CombatCommandHandler(
                _units, _executor, interrupter,
                _moveToCast, _clock);

            _skills = new SkillController(
                _units, catalog,
                new SimpleTargetFinder(),
                new DefaultSkillVariantSelector(),
                sequence,
                _commands,
                _moveToCast,
                _clock);
            
            _moveToCast.SetSkillController(_skills);
        }

        private void Update()
        {
            _commands.Drain(
                _handler, 1024);
            _executor.Tick(UnityEngine.Time.deltaTime);
            _deliveries.Tick(UnityEngine.Time.deltaTime);
            _commands.Drain(
                _handler, 1024);

            foreach (var unit in _units.All.OfType<ICombatStatusOwner>())
            {
                unit.Buffs.Tick(_clock.Now);
            }

            foreach (var actor in _unitActors)
            {
                actor.SyncPresentation();
            }
        }

        private WorldSnapshot CreateWorldSnapshot()
        {
            return CombatWorldSnapshot.Create(_units);
        }
        
        public SkillController Skills => _skills;
        public ICombatUnitRepository Units => _units;
    }
}