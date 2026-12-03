<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('brands', function (Blueprint $table) {
            $table->id();
            $table->string('name', 80);
            $table->string('slug', 80);
            $table->string('image', 255);
            $table->integer('since');
            $table->string('country', 25);
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('brands');
    }
};
