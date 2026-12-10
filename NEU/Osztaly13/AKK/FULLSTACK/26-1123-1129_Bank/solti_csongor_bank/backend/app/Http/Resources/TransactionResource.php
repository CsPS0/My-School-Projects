<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

class TransactionResource extends JsonResource
{
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'transaction_at' => $this->transaction_at,
            'note' => $this->note,
            'amount' => (float) $this->amount,
            'sender_account' => new AccountResource($this->whenLoaded('senderAccount')),
            'recipient_account' => new AccountResource($this->whenLoaded('recipientAccount')),
        ];
    }
}
