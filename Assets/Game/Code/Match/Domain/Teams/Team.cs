using System;
using Extensions;
using UnityEngine;

namespace Match.Domain.Teams
{
    public readonly struct Team : IEquatable<Team>
    {
        private readonly int _id;

        public Team(string teamId)
        {
            _id = teamId.GetDeterministicHashCode();
            Debug.Log($"Create a team with id: {teamId} and hash: {_id}");
        }
        public Team(int id) => _id = id;
        public bool Equals(Team other) => _id == other._id;
        public override bool Equals(object obj) => obj is Team other && Equals(other);
        public override int GetHashCode() => _id;
        public static bool operator ==(Team left, Team right) => left.Equals(right);
        public static bool operator !=(Team left, Team right) => !left.Equals(right);
        public override string ToString()
        {
            return _id.ToString();
        }
    }
}