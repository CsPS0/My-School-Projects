<?php

namespace App\Http\Controllers;

use App\Http\Requests\TeaRequest;
use App\Http\Resources\TeaResource;
use App\Models\Tea;
use Illuminate\Http\Request;

class TeaController extends Controller
{
    public function index(Request $request)
    {
        $teas = Tea::query();

        if ($request->filled('format')) {
            $teas->where('format', $request->query('format'));
        }

        return TeaResource::collection($teas->get());
    }

    public function store(TeaRequest $request)
    {
        return new TeaResource(Tea::create($request->validated()));
    }

    public function maxprice()
    {
        return ['data' => Tea::max('price')];
    }

    public function show(Tea $tea)
    {
        return new TeaResource($tea);
    }

    public function update(TeaRequest $request, Tea $tea)
    {
        $tea->update(['format' => null, ...$request->validated()]);

        return new TeaResource($tea);
    }

    public function destroy(Tea $tea)
    {
        $tea->delete();

        return response()->noContent();
    }
}
