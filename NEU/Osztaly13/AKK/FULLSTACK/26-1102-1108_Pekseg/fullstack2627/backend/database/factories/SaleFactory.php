<?php

namespace Database\Factories;

use App\Models\Location;
use Illuminate\Database\Eloquent\Factories\Factory;

/**
 * @extends \Illuminate\Database\Eloquent\Factories\Factory<\App\Models\Sale>
 */
class SaleFactory extends Factory
{
    /**
     * Define the model's default state.
     *
     * @return array<string, mixed>
     */
    public function definition(): array
    {
        return [
            'date' => fake()->dateTimeBetween('2026-10-10', '2026-11-05 23:59:59')->format('Y-m-d'),
            'location_id' => Location::inRandomOrder()->value('id'),
            'revenue' => fake()->numberBetween(30000, 50000),
        ];
    }
}
