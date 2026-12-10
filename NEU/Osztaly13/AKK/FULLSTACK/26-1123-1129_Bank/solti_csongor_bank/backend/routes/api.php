<?php

use App\Http\Controllers\AccountController;
use App\Http\Controllers\ClientController;
use App\Http\Controllers\TransactionController;
use Illuminate\Support\Facades\Route;

Route::apiResource('clients', ClientController::class)->whereNumber('client');
Route::apiResource('accounts', AccountController::class)->whereNumber('account');
Route::apiResource('transactions', TransactionController::class)
    ->only(['index', 'store', 'show'])
    ->whereNumber('transaction');
