using System.Collections.Generic;
using System.Linq;
using System;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using VRC.SDK3.Avatars.Components;
using VRC.SDKBase;

namespace top.kuriko.Unity.Common
{
    public static class AnimationUtils
    {
        public static AnimationClip CreateEmptyClip()
        {
            var clip = new AnimationClip();
            clip.SetCurve(
                "dummy",
                typeof(GameObject),
                "localPosition.x",
                new AnimationCurve { keys = new Keyframe[] { new() { time = 0, value = 0 }, new() { time = 1f / 60f, value = 0 } } });
            AnimationUtility.SetAnimationClipSettings(clip, new()
            {
                loopTime = false,
            });
            return clip;
        }

        public static AnimatorController CreateAnimator()
        {
            var animator = new AnimatorController();
            while (animator.layers.Length > 0)
                animator.RemoveLayer(animator.layers.Length - 1);
            return animator;
        }

        public static AnimatorControllerLayer AddLastLayer(this AnimatorController animator, string name)
        {
            animator.AddLayer(name);
            var layer = animator.layers[^1];
            layer.stateMachine.anyStatePosition = new Vector3(0, 0);
            layer.stateMachine.exitPosition = new Vector3(0, 50);
            layer.stateMachine.entryPosition = new Vector3(0, 100);
            layer.defaultWeight = 1f;
            return layer;
        }

        public static AnimatorState AddState(this AnimatorControllerLayer layer, string name, Motion motion = null)
        {
            var state = layer.stateMachine.AddState(name);
            state.writeDefaultValues = false;
            state.motion = motion == null ? CreateEmptyClip() : motion;
            state.speed = 1f;
            return state;
        }

        public static bool SetStatePosition(this AnimatorControllerLayer layer, AnimatorState state, Vector3 pos)
        {
            var css = layer.stateMachine.states.ToArray();
            for (var i = 0; i < css.Length; i++)
            {
                if (css[i].state == state)
                {
                    css[i].position = pos;
                    layer.stateMachine.states = css;
                    return true;
                }
            }
            return false;
        }

        private static void InitTransition(AnimatorStateTransition trans, IEnumerable<AnimatorCondition> conditions = null)
        {
            trans.hasExitTime = false;
            trans.hasFixedDuration = true;
            trans.duration = 0f;
            trans.exitTime = 0f;
            var hasCondition = false;
            if (conditions != null)
            {
                foreach (var c in conditions)
                {
                    trans.AddCondition(c.mode, c.threshold, c.parameter);
                    hasCondition = true;
                }
            }
            if (!hasCondition)
            {
                trans.hasExitTime = true;
                trans.exitTime = 1 / 60f;
            }
        }

        public static AnimatorStateTransition AddTransitionTo(this AnimatorState from, AnimatorState to, IEnumerable<AnimatorCondition> conditions = null)
        {
            var trans = from.AddTransition(to);
            InitTransition(trans, conditions);
            return trans;
        }

        public static AnimatorStateTransition AddTransitionTo(this AnimatorState from, AnimatorState to, params AnimatorCondition[] conditions)
        => from.AddTransitionTo(to, conditions.AsEnumerable());

        public static AnimatorStateTransition AddExitTransition(this AnimatorState from, IEnumerable<AnimatorCondition> conditions = null)
        {
            var trans = from.AddExitTransition();
            InitTransition(trans, conditions);
            return trans;
        }

        public static AnimatorStateTransition AddExitTransition(this AnimatorState from, params AnimatorCondition[] conditions)
        => from.AddExitTransition(conditions.AsEnumerable());
    }
}
