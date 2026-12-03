<?php

namespace Database\Seeders;

use Illuminate\Database\Console\Seeds\WithoutModelEvents;
use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;

class TeaSeeder extends Seeder
{
    /**
     * Run the database seeds.
     */
    public function run(): void
    {
         DB::table('teas')->insert([
            [
                'id'       => 1,
                'brand_id' => 1,
                'name'     => 'Lipton natúr zöld tea 25 filter',
                'range'    => 'green',
                'format'   => 'tea bag',
                'qty'      => 25,
                'unit'     => 'db',
                'price'    => '579',
            ],
            [
                'id'       => 2,
                'brand_id' => 1,
                'name'     => 'Lipton menta ízesítésű zöld tea 25 filter',
                'range'    => 'green',
                'format'   => 'tea bag',
                'qty'      => 25,
                'unit'     => 'db',
                'price'    => '579',
            ],
            [
                'id'       => 3,
                'brand_id' => 1,
                'name'     => 'Lipton Earl Grey Classic bergamott ízesítésű fekete tea 50 filter',
                'range'    => 'black',
                'format'   => 'tea bag',
                'qty'      => 50,
                'unit'     => 'db',
                'price'    => '949',
            ],
            [
                'id'       => 4,
                'brand_id' => 1,
                'name'     => 'Lipton Yellow Label ízesített fekete tea 25 filter 50 g',
                'range'    => 'black',
                'format'   => 'tea bag',
                'qty'      => 25,
                'unit'     => 'db',
                'price'    => '579',
            ],
            [
                'id'       => 5,
                'brand_id' => 1,
                'name'     => 'Lipton Yellow Label ízesített fekete tea 50 filter 100 g',
                'range'    => 'black',
                'format'   => 'tea bag',
                'qty'      => 50,
                'unit'     => 'db',
                'price'    => '949',
            ],
            [
                'id'       => 6,
                'brand_id' => 1,
                'name'     => 'Lipton Special Collection English Breakfast fekete tea 25 filter',
                'range'    => 'black',
                'format'   => 'tea bag',
                'qty'      => 25,
                'unit'     => 'db',
                'price'    => '579',
            ],
            [
                'id'       => 7,
                'brand_id' => 1,
                'name'     => 'Lipton Ice Tea citromízű szénsavmentes üdítőital cukorral és édesítőszerrel 500 ml',
                'range'    => 'black',
                'format'   => 'bottle',
                'qty'      => 500,
                'unit'     => 'ml',
                'price'    => '269',
            ],
            [
                'id'       => 8,
                'brand_id' => 1,
                'name'     => 'Lipton Green Ice Tea szénsavmentes üdítőital cukorral és édesítőszerrel 500 ml',
                'range'    => 'green',
                'format'   => null,
                'qty'      => 500,
                'unit'     => 'ml',
                'price'    => '269',
            ],
            [
                'id'       => 9,
                'brand_id' => 1,
                'name'     => 'Lipton Green Ice Tea szénsavmentes üdítőital cukorral és édesítőszerrel 1,5 l',
                'range'    => 'green',
                'format'   => 'bottle',
                'qty'      => 1500,
                'unit'     => 'ml',
                'price'    => '349',
            ],
            [
                'id'       => 10,
                'brand_id' => 1,
                'name'     => 'Lipton Cherry Love cseresznye és eper ízű gyümölcstea 20 filter',
                'range'    => 'fruit',
                'format'   => 'tea bag',
                'qty'      => 20,
                'unit'     => 'db',
                'price'    => '659',
            ],
            [
                'id'       => 11,
                'brand_id' => 1,
                'name'     => 'Lipton Ice Tea citromízű szénsavmentes üdítőital cukorral és édesítőszerrel 330 ml',
                'range'    => 'black',
                'format'   => 'can',
                'qty'      => 330,
                'unit'     => 'ml',
                'price'    => '219',
            ],
            [
                'id'       => 12,
                'brand_id' => 1,
                'name'     => 'Lipton Ice Tea őszibarack ízű szénsavmentes üdítőital cukorral és édesítőszerrel 330 ml',
                'range'    => 'black',
                'format'   => 'can',
                'qty'      => 330,
                'unit'     => 'ml',
                'price'    => '219',
            ],
            [
                'id'       => 13,
                'brand_id' => 1,
                'name'     => 'Lipton Green Ice Tea szénsavmentes üdítőital cukorral és édesítőszerrel 330 ml',
                'range'    => 'black',
                'format'   => 'can',
                'qty'      => 330,
                'unit'     => 'ml',
                'price'    => '219',
            ],
            [
                'id'       => 14,
                'brand_id' => 1,
                'name'     => 'Lipton Intense Black fekete tea 25 filter',
                'range'    => 'black',
                'format'   => 'tea bag',
                'qty'      => 25,
                'unit'     => 'db',
                'price'    => '579',
            ],
        ]);
    }
}
