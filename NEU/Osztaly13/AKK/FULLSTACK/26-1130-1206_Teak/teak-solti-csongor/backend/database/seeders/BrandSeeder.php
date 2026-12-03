<?php

namespace Database\Seeders;

use Illuminate\Database\Console\Seeds\WithoutModelEvents;
use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;

class BrandSeeder extends Seeder
{
    /**
     * Run the database seeds.
     */
    public function run(): void
    {
        DB::table('brands')->insert([
            [
                'id'      => 1,
                'name'    => 'Lipton',
                'slug'    => 'lipton',
                'image'   => 'lipton.png',
                'since'   => 1890,
                'country' => 'Egyesült Királyság',
            ],
            [
                'id'      => 2,
                'name'    => 'Tetley',
                'slug'    => 'tetley',
                'image'   => 'tetley.png',
                'since'   => 1837,
                'country' => 'Egyesült Királyság',
            ],
            [
                'id'      => 3,
                'name'    => 'Twinings',
                'slug'    => 'twinings',
                'image'   => 'twinings.png',
                'since'   => 1706,
                'country' => 'Egyesült Királyság',
            ],
            [
                'id'      => 4,
                'name'    => 'Dilmah',
                'slug'    => 'dolman',
                'image'   => 'dilmah.jpg',
                'since'   => 1988,
                'country' => 'Sri Lanka',
            ],
            [
                'id'      => 5,
                'name'    => 'Teekanne',
                'slug'    => 'teekanne',
                'image'   => 'teekanne.svg',
                'since'   => 1882,
                'country' => 'Németország',
            ],
            [
                'id'      => 6,
                'name'    => 'Lancashire Tea',
                'slug'    => 'lancashire-tea',
                'image'   => 'lancashire-tea.png',
                'since'   => 2005,
                'country' => 'Egyesült Királyság',
            ],
            [
                'id'      => 7,
                'name'    => "Barry's Tea",
                'slug'    => 'barrys-tea',
                'image'   => 'barrys-tea.png',
                'since'   => 1901,
                'country' => 'Írország',
            ],
        ]);
    }
}
