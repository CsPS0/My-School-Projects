<?php

namespace App\Http\Controllers;

use App\Http\Requests\ClientRequest;
use App\Http\Resources\ClientResource;
use App\Models\Client;
use Illuminate\Database\QueryException;

class ClientController extends Controller
{
    public function index()
    {
        return ClientResource::collection(Client::with('accounts')->get());
    }

    public function store(ClientRequest $request)
    {
        $client = Client::create($request->validated());

        return new ClientResource($client->load('accounts'));
    }

    public function show(Client $client)
    {
        return new ClientResource($client->load('accounts'));
    }

    public function update(ClientRequest $request, Client $client)
    {
        $client->update($request->validated());

        return new ClientResource($client->load('accounts'));
    }

    public function destroy(Client $client)
    {
        try {
            $client->delete();
        } catch (QueryException $e) {
            // a client that still has accounts can't be deleted (foreign key)
            return response()->json(['message' => 'Nem sikerült törölni az ügyfelet, mert még vannak bankszámlái!'], 500);
        }

        return response()->noContent();
    }
}
