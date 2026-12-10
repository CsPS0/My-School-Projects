<?php

namespace App\Http\Controllers;

use App\Http\Resources\LocationResource;
use App\Models\Location;
use Illuminate\Http\Request;
use Illuminate\Support\Str;

class LocationController extends Controller
{
    public function index(Request $request)
    {
        $locations = Location::all();

        if ($request->filled('city')) {
            // the city is the part of the address before the first comma
            $locations = $locations->filter(
                fn (Location $location) => Str::contains(Str::before($location->address, ','), $request->query('city'), true)
            )->values();
        }

        return LocationResource::collection($locations);
    }

    public function show(Location $location)
    {
        return new LocationResource($location);
    }
}
