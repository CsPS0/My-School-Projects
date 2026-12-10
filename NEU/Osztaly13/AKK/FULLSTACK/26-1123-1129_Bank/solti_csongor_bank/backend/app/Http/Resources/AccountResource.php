<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

class AccountResource extends JsonResource
{
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'type' => $this->type,
            'name' => $this->name,
            'balance' => (float) $this->balance,   // decimal columns come back as strings, Swagger wants a number
            'client' => new ClientResource($this->whenLoaded('client')),
            'sent_transactions' => TransactionResource::collection($this->whenLoaded('sentTransactions')),
            'received_transactions' => TransactionResource::collection($this->whenLoaded('receivedTransactions')),
        ];
    }
}
