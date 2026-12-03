<?php

use App\Http\Controllers\BrandController;
use App\Http\Controllers\TeaController;
use Illuminate\Support\Facades\Route;

Route::get('teas/maxprice', [TeaController::class, 'maxprice'])->name('teas.maxprice');
Route::apiResource('teas', TeaController::class)->whereNumber('tea');
Route::apiResource('brand', BrandController::class)->whereNumber('brand');
