using System;

namespace Module8Challenge
{
    // VideoGame class serves as a blueprint for a video game object
    public class VideoGame
    {
        // Name of the video game (must be set when creating the object)
        public required string Name { get; set; }

        // Genre of the video game (must be set when creating the object)
        public required string Genre { get; set; }

        // Rating of the video game (out of 5)
        public double Rating { get; set; }
    }
}