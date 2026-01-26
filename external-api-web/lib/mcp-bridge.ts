const MCP_BRIDGE_URL = process.env.MCP_BRIDGE_URL || 'http://localhost:5004';

export interface McpTool {
  name: string;
  description: string;
  inputSchema: {
    type: string;
    properties: Record<string, any>;
    required: string[];
  };
}

export interface McpToolCallResult {
  result: any;
}

export class McpBridgeClient {
  async getTools(): Promise<McpTool[]> {
    const response = await fetch(`${MCP_BRIDGE_URL}/mcp/tools`);
    if (!response.ok) {
      throw new Error(`Failed to get tools: ${response.statusText}`);
    }
    const data = await response.json();
    return data.tools || [];
  }

  async callTool(toolName: string, args: Record<string, any>): Promise<any> {
    const response = await fetch(`${MCP_BRIDGE_URL}/mcp/tools/${toolName}/call`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({ arguments: args }),
    });

    if (!response.ok) {
      throw new Error(`Failed to call tool ${toolName}: ${response.statusText}`);
    }

    const data: McpToolCallResult = await response.json();
    return data.result;
  }
}

export const mcpClient = new McpBridgeClient();