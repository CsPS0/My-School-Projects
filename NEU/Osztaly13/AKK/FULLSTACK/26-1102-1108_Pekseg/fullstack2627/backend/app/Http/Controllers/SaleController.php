<?php

namespace App\Http\Controllers;

use App\Http\Resources\SaleResource;
use App\Models\Sale;
use Illuminate\Http\Request;

class SaleController extends Controller
{
    public function index()
    {
        return SaleResource::collection(Sale::all());
    }

    public function show(Sale $sale)
    {
        return new SaleResource($sale);
    }

    public function sum(Request $request)
    {
        $sales = Sale::query();

        if ($request->filled('date')) {
            $sales->where('date', $request->query('date'));
        }

        if ($request->filled('location_id')) {
            $sales->where('location_id', $request->query('location_id'));
        }

        return ['data' => (float) $sales->sum('revenue')];
    }
}
