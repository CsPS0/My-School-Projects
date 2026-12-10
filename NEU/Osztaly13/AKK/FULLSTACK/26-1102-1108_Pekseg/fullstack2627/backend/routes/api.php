<?php

use App\Http\Controllers\LocationController;
use App\Http\Controllers\ProductController;
use App\Http\Controllers\SaleController;
use Illuminate\Support\Facades\Route;

Route::apiResource('products', ProductController::class)->only(['index', 'show'])->whereNumber('product');
Route::apiResource('locations', LocationController::class)->only(['index', 'show'])->whereNumber('location');
Route::get('sales/sum', [SaleController::class, 'sum'])->name('sales.sum');
Route::apiResource('sales', SaleController::class)->only(['index', 'show'])->whereNumber('sale');
