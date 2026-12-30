using System;
using DooDesch.Compat;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Rollin.Compat
{
    /// <summary>
    /// Game members that 0.4.7 and 0.4.8 name or type differently. They are reached by name, so one DLL runs on both:
    /// 0.4.7 lists wheel colliders in <c>driveWheels</c>, <c>steerWheels</c> and <c>handbrakeWheels</c>, 0.4.8 lists the
    /// wheels in <c>_driveWheels</c>, <c>_steerWheels</c> and <c>_handbrakeWheels</c>.
    /// </summary>
    internal static class GameMembers
    {
        /// <summary>
        /// Names the wheels the game drives, steers and holds with the handbrake, one left and right pair each. Throws
        /// when this game version takes none of the known shapes.
        /// </summary>
        internal static void SetWheelRoles(this LandVehicle v, Wheel frontLeft, Wheel frontRight, Wheel rearLeft, Wheel rearRight)
        {
            string drive = SetRole(v, rearLeft, rearRight, "_driveWheels", "driveWheels");
            string steer = SetRole(v, frontLeft, frontRight, "_steerWheels", "steerWheels");
            string handbrake = SetRole(v, rearLeft, rearRight, "_handbrakeWheels", "handbrakeWheels");
            Core.Log.Msg("[Compat] wheel roles set: " + drive + " = rear, " + steer + " = front, " + handbrake + " = rear.");
        }

        /// <summary>Writes one pair into the array the game has, as wheels or colliders; returns the member's name.</summary>
        private static string SetRole(LandVehicle v, Wheel left, Wheel right, string name, string legacyName)
        {
            var member = typeof(LandVehicle).GetProperty(name) ?? typeof(LandVehicle).GetProperty(legacyName);
            if (member == null) throw new InvalidOperationException("this game version has neither " + name + " nor " + legacyName);

            object pair;
            if (member.PropertyType == typeof(Il2CppReferenceArray<Wheel>)) pair = Interop.Arr(left, right);
            else if (member.PropertyType == typeof(Il2CppReferenceArray<WheelCollider>)) pair = Interop.Arr(left.wheelCollider, right.wheelCollider);
            else throw new InvalidOperationException(member.Name + " is a " + member.PropertyType.Name + " in this game version");

            if (!GameCompat.Set(v, pair, member.Name)) throw new InvalidOperationException("could not write " + member.Name);
            return member.Name;
        }

        /// <summary>Sets the motor torque of every driven wheel. Throws when the driven wheels cannot be read.</summary>
        internal static void SetDriveTorque(this LandVehicle v, float torque)
        {
            object wheels = GameCompat.Get<object>(v, "_driveWheels", "driveWheels");
            switch (wheels)
            {
                case Il2CppReferenceArray<WheelCollider> colliders:
                    foreach (var c in colliders) if (c != null) c.motorTorque = torque;
                    break;
                case Il2CppReferenceArray<Wheel> all:
                    foreach (var w in all) if (w != null && w.wheelCollider != null) w.wheelCollider.motorTorque = torque;
                    break;
                default:
                    throw new InvalidOperationException("the driven wheels are " + (wheels?.GetType().Name ?? "missing") + " in this game version");
            }
        }
    }
}
