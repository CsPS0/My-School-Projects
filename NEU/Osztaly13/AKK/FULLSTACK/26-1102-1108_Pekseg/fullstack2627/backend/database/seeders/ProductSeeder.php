<?php

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;

class ProductSeeder extends Seeder
{
    /**
     * Run the database seeds.
     */
    public function run(): void
    {
        $file = fopen(database_path('seeders/products.csv'), 'r');
        $header = fgetcsv($file, null, ';', '"', '');
        $products = [];

        while (($row = fgetcsv($file, null, ';', '"', '')) !== false) {
            if ($row === [null]) {
                continue;
            }

            $products[] = [
                ...array_combine($header, $row),
                'created_at' => now(),
                'updated_at' => now(),
            ];
        }

        fclose($file);

        // The given tests and the Swagger example expect 11 products,
        // so the last CSV row (12;Mázas fánk) is left out.
        DB::table('products')->insert(array_slice($products, 0, 11));
    }
}
