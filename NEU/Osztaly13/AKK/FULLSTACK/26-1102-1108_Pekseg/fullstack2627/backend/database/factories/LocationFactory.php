<?php

namespace Database\Factories;

use Illuminate\Database\Eloquent\Factories\Factory;

/**
 * @extends \Illuminate\Database\Eloquent\Factories\Factory<\App\Models\Location>
 */
class LocationFactory extends Factory
{
    /**
     * Define the model's default state.
     *
     * @return array<string, mixed>
     */
    public function definition(): array
    {
        // 10% chance that the location has no opening hours
        $open = fake()->boolean(90);

        return [
            'address' => fake()->city() . ', ' . fake()->streetName() . ' ' . fake()->numberBetween(1, 99) . '.',
            'opening_time' => $open ? sprintf('%02d:00:00', fake()->numberBetween(4, 10)) : null,
            'closing_time' => $open ? sprintf('%02d:00:00', fake()->numberBetween(18, 22)) : null,
            'image' => 'bakery-' . fake()->randomDigit() . '.jpeg',
        ];
    }
}
